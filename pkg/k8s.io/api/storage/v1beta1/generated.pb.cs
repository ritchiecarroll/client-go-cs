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

namespace go.k8s.io.api.storage;

using fmt = fmt_package;
using io = io_package;
using sort = sort_package;
using k8s_io_api_core_v1 = global::go.k8s.io.api.core.v1_package;
using v11 = global::go.k8s.io.api.core.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using math_bits = math.bits_package;
using reflect = reflect_package;
using strings = strings_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1beta1_package {

internal static void Reset⁔(/*this*/ ref CSIDriver m) { m = new CSIDriver(); }

internal static void Reset⁔(/*this*/ ref CSIDriverList m) { m = new CSIDriverList(); }

internal static void Reset⁔(/*this*/ ref CSIDriverSpec m) { m = new CSIDriverSpec(); }

internal static void Reset⁔(/*this*/ ref CSINode m) { m = new CSINode(); }

internal static void Reset⁔(/*this*/ ref CSINodeDriver m) { m = new CSINodeDriver(); }

internal static void Reset⁔(/*this*/ ref CSINodeList m) { m = new CSINodeList(); }

internal static void Reset⁔(/*this*/ ref CSINodeSpec m) { m = new CSINodeSpec(); }

internal static void Reset⁔(/*this*/ ref CSINodeStatus m) { m = new CSINodeStatus(); }

internal static void Reset⁔(/*this*/ ref CSIStorageCapacity m) { m = new CSIStorageCapacity(); }

internal static void Reset⁔(/*this*/ ref CSIStorageCapacityList m) { m = new CSIStorageCapacityList(); }

internal static void Reset⁔(/*this*/ ref StorageClass m) { m = new StorageClass(); }

internal static void Reset⁔(/*this*/ ref StorageClassList m) { m = new StorageClassList(); }

internal static void Reset⁔(/*this*/ ref StorageHealth m) { m = new StorageHealth(); }

internal static void Reset⁔(/*this*/ ref StorageHealthCondition m) { m = new StorageHealthCondition(); }

internal static void Reset⁔(/*this*/ ref TokenRequest m) { m = new TokenRequest(); }

internal static void Reset⁔(/*this*/ ref VolumeAttachment m) { m = new VolumeAttachment(); }

internal static void Reset⁔(/*this*/ ref VolumeAttachmentList m) { m = new VolumeAttachmentList(); }

internal static void Reset⁔(/*this*/ ref VolumeAttachmentSource m) { m = new VolumeAttachmentSource(); }

internal static void Reset⁔(/*this*/ ref VolumeAttachmentSpec m) { m = new VolumeAttachmentSpec(); }

internal static void Reset⁔(/*this*/ ref VolumeAttachmentStatus m) { m = new VolumeAttachmentStatus(); }

internal static void Reset⁔(/*this*/ ref VolumeAttributesClass m) { m = new VolumeAttributesClass(); }

internal static void Reset⁔(/*this*/ ref VolumeAttributesClassList m) { m = new VolumeAttributesClassList(); }

internal static void Reset⁔(/*this*/ ref VolumeError m) { m = new VolumeError(); }

internal static void Reset⁔(/*this*/ ref VolumeNodeResources m) { m = new VolumeNodeResources(); }

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSIDriver> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSIDriver> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<CSIDriver> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSIDriverList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSIDriverList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref CSIDriverList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSIDriverSpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSIDriverSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref CSIDriverSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.PreventPodSchedulingIfMissing != nil) {
        i--;
        if (m.PreventPodSchedulingIfMissing.Value) {
            dAtA[i] = 1;
        } else {
            dAtA[i] = 0;
        }
        i--;
        dAtA[i] = 0x58;
    }
    if (m.ServiceAccountTokenInSecrets != nil) {
        i--;
        if (m.ServiceAccountTokenInSecrets.Value) {
            dAtA[i] = 1;
        } else {
            dAtA[i] = 0;
        }
        i--;
        dAtA[i] = 0x50;
    }
    if (m.NodeAllocatableUpdatePeriodSeconds != nil) {
        i = encodeVarintGenerated(dAtA, i, (uint64)(m.NodeAllocatableUpdatePeriodSeconds.Value));
        i--;
        dAtA[i] = 0x48;
    }
    if (m.SELinuxMount != nil) {
        i--;
        if (m.SELinuxMount.Value) {
            dAtA[i] = 1;
        } else {
            dAtA[i] = 0;
        }
        i--;
        dAtA[i] = 0x40;
    }
    if (m.RequiresRepublish != nil) {
        i--;
        if (m.RequiresRepublish.Value) {
            dAtA[i] = 1;
        } else {
            dAtA[i] = 0;
        }
        i--;
        dAtA[i] = 0x38;
    }
    if (len(m.TokenRequests) > 0) {
        for (nint iNdEx = len(m.TokenRequests) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.TokenRequests[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0x32;
        }
    }
    if (m.FSGroupPolicy != nil) {
        i -= len(m.FSGroupPolicy.Value);
        copy(dAtA.slice(i), m.FSGroupPolicy.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.FSGroupPolicy.Value));
        i--;
        dAtA[i] = 0x2a;
    }
    if (m.StorageCapacity != nil) {
        i--;
        if (m.StorageCapacity.Value) {
            dAtA[i] = 1;
        } else {
            dAtA[i] = 0;
        }
        i--;
        dAtA[i] = 0x20;
    }
    if (len(m.VolumeLifecycleModes) > 0) {
        for (nint iNdEx = len(m.VolumeLifecycleModes) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.VolumeLifecycleModes[iNdEx]);
            copy(dAtA.slice(i), m.VolumeLifecycleModes[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.VolumeLifecycleModes[iNdEx]));
            i--;
            dAtA[i] = 0x1a;
        }
    }
    if (m.PodInfoOnMount != nil) {
        i--;
        if (m.PodInfoOnMount.Value) {
            dAtA[i] = 1;
        } else {
            dAtA[i] = 0;
        }
        i--;
        dAtA[i] = 0x10;
    }
    if (m.AttachRequired != nil) {
        i--;
        if (m.AttachRequired.Value) {
            dAtA[i] = 1;
        } else {
            dAtA[i] = 0;
        }
        i--;
        dAtA[i] = 0x8;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSINode> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSINode> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<CSINode> Ꮡm, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSINodeDriver> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSINodeDriver> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref CSINodeDriver m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.Allocatable != nil) {
        {
            var (size, err) = m.Allocatable.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x22;
    }
    if (len(m.TopologyKeys) > 0) {
        for (nint iNdEx = len(m.TopologyKeys) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.TopologyKeys[iNdEx]);
            copy(dAtA.slice(i), m.TopologyKeys[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.TopologyKeys[iNdEx]));
            i--;
            dAtA[i] = 0x1a;
        }
    }
    i -= len(m.NodeID);
    copy(dAtA.slice(i), m.NodeID);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.NodeID));
    i--;
    dAtA[i] = 0x12;
    i -= len(m.Name);
    copy(dAtA.slice(i), m.Name);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Name));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSINodeList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSINodeList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref CSINodeList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSINodeSpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSINodeSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref CSINodeSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Drivers) > 0) {
        for (nint iNdEx = len(m.Drivers) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Drivers[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSINodeStatus> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSINodeStatus> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref CSINodeStatus m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.StorageHealth) > 0) {
        for (nint iNdEx = len(m.StorageHealth) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.StorageHealth[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSIStorageCapacity> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSIStorageCapacity> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<CSIStorageCapacity> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.MaximumVolumeSize != nil) {
        {
            var (size, err) = m.MaximumVolumeSize.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x2a;
    }
    if (m.Capacity != nil) {
        {
            var (size, err) = m.Capacity.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x22;
    }
    i -= len(m.StorageClassName);
    copy(dAtA.slice(i), m.StorageClassName);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.StorageClassName));
    i--;
    dAtA[i] = 0x1a;
    if (m.NodeTopology != nil) {
        {
            var (size, err) = m.NodeTopology.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x12;
    }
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<CSIStorageCapacityList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<CSIStorageCapacityList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref CSIStorageCapacityList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageClass> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageClass> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<StorageClass> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.AllowedTopologies) > 0) {
        for (nint iNdEx = len(m.AllowedTopologies) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.AllowedTopologies[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0x42;
        }
    }
    if (m.VolumeBindingMode != nil) {
        i -= len(m.VolumeBindingMode.Value);
        copy(dAtA.slice(i), m.VolumeBindingMode.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.VolumeBindingMode.Value));
        i--;
        dAtA[i] = 0x3a;
    }
    if (m.AllowVolumeExpansion != nil) {
        i--;
        if (m.AllowVolumeExpansion.Value) {
            dAtA[i] = 1;
        } else {
            dAtA[i] = 0;
        }
        i--;
        dAtA[i] = 0x30;
    }
    if (len(m.MountOptions) > 0) {
        for (nint iNdEx = len(m.MountOptions) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.MountOptions[iNdEx]);
            copy(dAtA.slice(i), m.MountOptions[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.MountOptions[iNdEx]));
            i--;
            dAtA[i] = 0x2a;
        }
    }
    if (m.ReclaimPolicy != nil) {
        i -= len(m.ReclaimPolicy.Value);
        copy(dAtA.slice(i), m.ReclaimPolicy.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.ReclaimPolicy.Value));
        i--;
        dAtA[i] = 0x22;
    }
    if (len(m.Parameters) > 0) {
        var keysForParameters = new slice<@string>(0, len(m.Parameters));
        foreach (var (k, _) in m.Parameters) {
            keysForParameters = append(keysForParameters, (@string)k);
        }
        sort.Strings(keysForParameters);
        for (nint iNdEx = len(keysForParameters) - 1; iNdEx >= 0; iNdEx--) {
            @string v = m.Parameters[((@string)keysForParameters[iNdEx])];
            nint baseI = i;
            i -= len(v);
            copy(dAtA.slice(i), v);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(v));
            i--;
            dAtA[i] = 0x12;
            i -= len(keysForParameters[iNdEx]);
            copy(dAtA.slice(i), keysForParameters[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(keysForParameters[iNdEx]));
            i--;
            dAtA[i] = 0xa;
            i = encodeVarintGenerated(dAtA, i, (uint64)(baseI - i));
            i--;
            dAtA[i] = 0x1a;
        }
    }
    i -= len(m.Provisioner);
    copy(dAtA.slice(i), m.Provisioner);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Provisioner));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageClassList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageClassList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref StorageClassList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageHealth> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageHealth> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref StorageHealth m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.HealthConditions) > 0) {
        for (nint iNdEx = len(m.HealthConditions) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = Ꮡ(m.HealthConditions, iNdEx).MarshalToSizedBuffer(dAtA.slice(0, i));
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
    i -= len(m.Name);
    copy(dAtA.slice(i), m.Name);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Name));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<StorageHealthCondition> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<StorageHealthCondition> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<StorageHealthCondition> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    {
        var (size, err) = Ꮡm.ᏑLastTransitionTime.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x32;
    if (m.VolumeMode != nil) {
        i -= len(m.VolumeMode.Value);
        copy(dAtA.slice(i), m.VolumeMode.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.VolumeMode.Value));
        i--;
        dAtA[i] = 0x2a;
    }
    if (m.AccessMode != nil) {
        i -= len(m.AccessMode.Value);
        copy(dAtA.slice(i), m.AccessMode.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.AccessMode.Value));
        i--;
        dAtA[i] = 0x22;
    }
    i -= len(m.Message);
    copy(dAtA.slice(i), m.Message);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Message));
    i--;
    dAtA[i] = 0x1a;
    i -= len(m.Reason);
    copy(dAtA.slice(i), m.Reason);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Reason));
    i--;
    dAtA[i] = 0x12;
    i -= len(m.Status);
    copy(dAtA.slice(i), m.Status);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Status));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<TokenRequest> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<TokenRequest> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref TokenRequest m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.ExpirationSeconds != nil) {
        i = encodeVarintGenerated(dAtA, i, (uint64)(m.ExpirationSeconds.Value));
        i--;
        dAtA[i] = 0x10;
    }
    i -= len(m.Audience);
    copy(dAtA.slice(i), m.Audience);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Audience));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeAttachment> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeAttachment> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<VolumeAttachment> Ꮡm, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeAttachmentList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeAttachmentList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref VolumeAttachmentList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeAttachmentSource> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeAttachmentSource> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref VolumeAttachmentSource m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.InlineVolumeSpec != nil) {
        {
            var (size, err) = m.InlineVolumeSpec.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x12;
    }
    if (m.PersistentVolumeName != nil) {
        i -= len(m.PersistentVolumeName.Value);
        copy(dAtA.slice(i), m.PersistentVolumeName.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.PersistentVolumeName.Value));
        i--;
        dAtA[i] = 0xa;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeAttachmentSpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeAttachmentSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref VolumeAttachmentSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    i -= len(m.NodeName);
    copy(dAtA.slice(i), m.NodeName);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.NodeName));
    i--;
    dAtA[i] = 0x1a;
    {
        var (size, err) = m.Source.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x12;
    i -= len(m.Attacher);
    copy(dAtA.slice(i), m.Attacher);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Attacher));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeAttachmentStatus> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeAttachmentStatus> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref VolumeAttachmentStatus m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.DetachError != nil) {
        {
            var (size, err) = m.DetachError.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x22;
    }
    if (m.AttachError != nil) {
        {
            var (size, err) = m.AttachError.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x1a;
    }
    if (len(m.AttachmentMetadata) > 0) {
        var keysForAttachmentMetadata = new slice<@string>(0, len(m.AttachmentMetadata));
        foreach (var (k, _) in m.AttachmentMetadata) {
            keysForAttachmentMetadata = append(keysForAttachmentMetadata, (@string)k);
        }
        sort.Strings(keysForAttachmentMetadata);
        for (nint iNdEx = len(keysForAttachmentMetadata) - 1; iNdEx >= 0; iNdEx--) {
            @string v = m.AttachmentMetadata[((@string)keysForAttachmentMetadata[iNdEx])];
            nint baseI = i;
            i -= len(v);
            copy(dAtA.slice(i), v);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(v));
            i--;
            dAtA[i] = 0x12;
            i -= len(keysForAttachmentMetadata[iNdEx]);
            copy(dAtA.slice(i), keysForAttachmentMetadata[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(keysForAttachmentMetadata[iNdEx]));
            i--;
            dAtA[i] = 0xa;
            i = encodeVarintGenerated(dAtA, i, (uint64)(baseI - i));
            i--;
            dAtA[i] = 0x12;
        }
    }
    i--;
    if (m.Attached) {
        dAtA[i] = 1;
    } else {
        dAtA[i] = 0;
    }
    i--;
    dAtA[i] = 0x8;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeAttributesClass> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeAttributesClass> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<VolumeAttributesClass> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Parameters) > 0) {
        var keysForParameters = new slice<@string>(0, len(m.Parameters));
        foreach (var (k, _) in m.Parameters) {
            keysForParameters = append(keysForParameters, (@string)k);
        }
        sort.Strings(keysForParameters);
        for (nint iNdEx = len(keysForParameters) - 1; iNdEx >= 0; iNdEx--) {
            @string v = m.Parameters[((@string)keysForParameters[iNdEx])];
            nint baseI = i;
            i -= len(v);
            copy(dAtA.slice(i), v);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(v));
            i--;
            dAtA[i] = 0x12;
            i -= len(keysForParameters[iNdEx]);
            copy(dAtA.slice(i), keysForParameters[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(keysForParameters[iNdEx]));
            i--;
            dAtA[i] = 0xa;
            i = encodeVarintGenerated(dAtA, i, (uint64)(baseI - i));
            i--;
            dAtA[i] = 0x1a;
        }
    }
    i -= len(m.DriverName);
    copy(dAtA.slice(i), m.DriverName);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.DriverName));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeAttributesClassList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeAttributesClassList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref VolumeAttributesClassList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeError> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeError> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<VolumeError> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.ErrorCode != nil) {
        i = encodeVarintGenerated(dAtA, i, (uint64)(m.ErrorCode.Value));
        i--;
        dAtA[i] = 0x18;
    }
    i -= len(m.Message);
    copy(dAtA.slice(i), m.Message);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Message));
    i--;
    dAtA[i] = 0x12;
    {
        var (size, err) = Ꮡm.ᏑTime.MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<VolumeNodeResources> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<VolumeNodeResources> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref VolumeNodeResources m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.Count != nil) {
        i = encodeVarintGenerated(dAtA, i, (uint64)(m.Count.Value));
        i--;
        dAtA[i] = 0x8;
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
internal static nint /*n*/ Size⁔(/*this*/ ж<CSIDriver> Ꮡm) {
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
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<CSIDriverList> Ꮡm) {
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
            ref var e = ref heap(new CSIDriver(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<CSIDriverSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.AttachRequired != nil) {
        n += 2;
    }
    if (m.PodInfoOnMount != nil) {
        n += 2;
    }
    if (len(m.VolumeLifecycleModes) > 0) {
        foreach (var (_, s) in range(m.VolumeLifecycleModes)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (m.StorageCapacity != nil) {
        n += 2;
    }
    if (m.FSGroupPolicy != nil) {
        l = len(m.FSGroupPolicy.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (len(m.TokenRequests) > 0) {
        foreach (var (_, vᴛ1) in range(m.TokenRequests)) {
            ref var e = ref heap(new TokenRequest(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (m.RequiresRepublish != nil) {
        n += 2;
    }
    if (m.SELinuxMount != nil) {
        n += 2;
    }
    if (m.NodeAllocatableUpdatePeriodSeconds != nil) {
        n += 1 + sovGenerated((uint64)(m.NodeAllocatableUpdatePeriodSeconds.Value));
    }
    if (m.ServiceAccountTokenInSecrets != nil) {
        n += 2;
    }
    if (m.PreventPodSchedulingIfMissing != nil) {
        n += 2;
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<CSINode> Ꮡm) {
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

internal static nint /*n*/ Size⁔(/*this*/ ж<CSINodeDriver> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Name);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.NodeID);
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.TopologyKeys) > 0) {
        foreach (var (_, s) in range(m.TopologyKeys)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (m.Allocatable != nil) {
        l = m.Allocatable.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<CSINodeList> Ꮡm) {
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
            ref var e = ref heap(new CSINode(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<CSINodeSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.Drivers) > 0) {
        foreach (var (_, vᴛ1) in range(m.Drivers)) {
            ref var e = ref heap(new CSINodeDriver(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<CSINodeStatus> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.StorageHealth) > 0) {
        foreach (var (_, vᴛ1) in range(m.StorageHealth)) {
            ref var e = ref heap(new StorageHealth(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<CSIStorageCapacity> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑObjectMeta.Size();
    n += 1 + l + sovGenerated((uint64)l);
    if (m.NodeTopology != nil) {
        l = m.NodeTopology.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    l = len(m.StorageClassName);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.Capacity != nil) {
        l = m.Capacity.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.MaximumVolumeSize != nil) {
        l = m.MaximumVolumeSize.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<CSIStorageCapacityList> Ꮡm) {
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
            ref var e = ref heap(new CSIStorageCapacity(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageClass> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑObjectMeta.Size();
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Provisioner);
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.Parameters) > 0) {
        foreach (var (k, v) in m.Parameters) {
            _ = k;
            _ = v;
            nint mapEntrySize = 1 + len(k) + sovGenerated((uint64)len(k)) + 1 + len(v) + sovGenerated((uint64)len(v));
            n += mapEntrySize + 1 + sovGenerated((uint64)mapEntrySize);
        }
    }
    if (m.ReclaimPolicy != nil) {
        l = len(m.ReclaimPolicy.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (len(m.MountOptions) > 0) {
        foreach (var (_, s) in range(m.MountOptions)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (m.AllowVolumeExpansion != nil) {
        n += 2;
    }
    if (m.VolumeBindingMode != nil) {
        l = len(m.VolumeBindingMode.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (len(m.AllowedTopologies) > 0) {
        foreach (var (_, vᴛ1) in range(m.AllowedTopologies)) {
            ref var e = ref heap(new v11.TopologySelectorTerm(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageClassList> Ꮡm) {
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
            ref var e = ref heap(new StorageClass(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageHealth> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Name);
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.HealthConditions) > 0) {
        foreach (var (_, vᴛ1) in range(m.HealthConditions)) {
            ref var e = ref heap(new StorageHealthCondition(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<StorageHealthCondition> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Status);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Reason);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Message);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.AccessMode != nil) {
        l = len(m.AccessMode.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.VolumeMode != nil) {
        l = len(m.VolumeMode.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    l = Ꮡm.ᏑLastTransitionTime.Size();
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<TokenRequest> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Audience);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.ExpirationSeconds != nil) {
        n += 1 + sovGenerated((uint64)(m.ExpirationSeconds.Value));
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeAttachment> Ꮡm) {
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

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeAttachmentList> Ꮡm) {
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
            ref var e = ref heap(new VolumeAttachment(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeAttachmentSource> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.PersistentVolumeName != nil) {
        l = len(m.PersistentVolumeName.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.InlineVolumeSpec != nil) {
        l = m.InlineVolumeSpec.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeAttachmentSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Attacher);
    n += 1 + l + sovGenerated((uint64)l);
    l = Ꮡm.ᏑSource.Size();
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.NodeName);
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeAttachmentStatus> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    n += 2;
    if (len(m.AttachmentMetadata) > 0) {
        foreach (var (k, v) in m.AttachmentMetadata) {
            _ = k;
            _ = v;
            nint mapEntrySize = 1 + len(k) + sovGenerated((uint64)len(k)) + 1 + len(v) + sovGenerated((uint64)len(v));
            n += mapEntrySize + 1 + sovGenerated((uint64)mapEntrySize);
        }
    }
    if (m.AttachError != nil) {
        l = m.AttachError.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.DetachError != nil) {
        l = m.DetachError.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeAttributesClass> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑObjectMeta.Size();
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.DriverName);
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.Parameters) > 0) {
        foreach (var (k, v) in m.Parameters) {
            _ = k;
            _ = v;
            nint mapEntrySize = 1 + len(k) + sovGenerated((uint64)len(k)) + 1 + len(v) + sovGenerated((uint64)len(v));
            n += mapEntrySize + 1 + sovGenerated((uint64)mapEntrySize);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeAttributesClassList> Ꮡm) {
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
            ref var e = ref heap(new VolumeAttributesClass(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeError> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑTime.Size();
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Message);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.ErrorCode != nil) {
        n += 1 + sovGenerated((uint64)(m.ErrorCode.Value));
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<VolumeNodeResources> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.Count != nil) {
        n += 1 + sovGenerated((uint64)(m.Count.Value));
    }
    return n;
}

internal static nint /*n*/ sovGenerated(uint64 x) {
    return (math_bits.Len64(x | 1) + 6) / 7;
}
internal static nint /*n*/ sozGenerated(uint64 x) {
    return sovGenerated((uint64)((x << 1) ^ (uint64)((int64)x >> 63)));
}
internal static @string String⁔(/*this*/ ж<CSIDriver> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&CSIDriver{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "CSIDriverSpec", "CSIDriverSpec", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSIDriverList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]CSIDriver{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new CSIDriver(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "CSIDriver", "CSIDriver", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&CSIDriverList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSIDriverSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForTokenRequests = "[]TokenRequest{";
    foreach (var (_, vᴛ1) in range(@this.TokenRequests)) {
        ref var f = ref heap(new TokenRequest(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForTokenRequests += strings.Replace(strings.Replace(Ꮡf.String(), "TokenRequest", "TokenRequest", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForTokenRequests += "}"u8;
    @string s = strings.Join(slice<@string>([@"&CSIDriverSpec{",
        @"AttachRequired:"u8 + valueToStringGenerated(@this.AttachRequired.OrTypedNil()) + @","u8,
        @"PodInfoOnMount:"u8 + valueToStringGenerated(@this.PodInfoOnMount.OrTypedNil()) + @","u8,
        @"VolumeLifecycleModes:"u8 + fmt.Sprintf("%v"u8, @this.VolumeLifecycleModes) + @","u8,
        @"StorageCapacity:"u8 + valueToStringGenerated(@this.StorageCapacity.OrTypedNil()) + @","u8,
        @"FSGroupPolicy:"u8 + valueToStringGenerated(@this.FSGroupPolicy.OrTypedNil()) + @","u8,
        @"TokenRequests:"u8 + repeatedStringForTokenRequests + @","u8,
        @"RequiresRepublish:"u8 + valueToStringGenerated(@this.RequiresRepublish.OrTypedNil()) + @","u8,
        @"SELinuxMount:"u8 + valueToStringGenerated(@this.SELinuxMount.OrTypedNil()) + @","u8,
        @"NodeAllocatableUpdatePeriodSeconds:"u8 + valueToStringGenerated(@this.NodeAllocatableUpdatePeriodSeconds.OrTypedNil()) + @","u8,
        @"ServiceAccountTokenInSecrets:"u8 + valueToStringGenerated(@this.ServiceAccountTokenInSecrets.OrTypedNil()) + @","u8,
        @"PreventPodSchedulingIfMissing:"u8 + valueToStringGenerated(@this.PreventPodSchedulingIfMissing.OrTypedNil()) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSINode> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&CSINode{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "CSINodeSpec", "CSINodeSpec", 1), @"&", @"", 1) + @","u8,
        @"Status:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑStatus.String(), "CSINodeStatus", "CSINodeStatus", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSINodeDriver> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&CSINodeDriver{",
        @"Name:"u8 + fmt.Sprintf("%v"u8, @this.Name) + @","u8,
        @"NodeID:"u8 + fmt.Sprintf("%v"u8, @this.NodeID) + @","u8,
        @"TopologyKeys:"u8 + fmt.Sprintf("%v"u8, @this.TopologyKeys) + @","u8,
        @"Allocatable:"u8 + strings.Replace(@this.Allocatable.String(), "VolumeNodeResources", "VolumeNodeResources", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSINodeList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]CSINode{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new CSINode(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "CSINode", "CSINode", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&CSINodeList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSINodeSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForDrivers = "[]CSINodeDriver{";
    foreach (var (_, vᴛ1) in range(@this.Drivers)) {
        ref var f = ref heap(new CSINodeDriver(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForDrivers += strings.Replace(strings.Replace(Ꮡf.String(), "CSINodeDriver", "CSINodeDriver", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForDrivers += "}"u8;
    @string s = strings.Join([@"&CSINodeSpec{",
        @"Drivers:"u8 + repeatedStringForDrivers + @","u8,
        @"}"
    ], "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSINodeStatus> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForStorageHealth = "[]StorageHealth{";
    foreach (var (_, vᴛ1) in range(@this.StorageHealth)) {
        ref var f = ref heap(new StorageHealth(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForStorageHealth += strings.Replace(strings.Replace(Ꮡf.String(), "StorageHealth", "StorageHealth", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForStorageHealth += "}"u8;
    @string s = strings.Join([@"&CSINodeStatus{",
        @"StorageHealth:"u8 + repeatedStringForStorageHealth + @","u8,
        @"}"
    ], "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSIStorageCapacity> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&CSIStorageCapacity{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"NodeTopology:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.NodeTopology.OrTypedNil()), "LabelSelector", "v1.LabelSelector", 1) + @","u8,
        @"StorageClassName:"u8 + fmt.Sprintf("%v"u8, @this.StorageClassName) + @","u8,
        @"Capacity:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.Capacity.OrTypedNil()), "Quantity", "resource.Quantity", 1) + @","u8,
        @"MaximumVolumeSize:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.MaximumVolumeSize.OrTypedNil()), "Quantity", "resource.Quantity", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<CSIStorageCapacityList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]CSIStorageCapacity{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new CSIStorageCapacity(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "CSIStorageCapacity", "CSIStorageCapacity", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&CSIStorageCapacityList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageClass> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForAllowedTopologies = "[]TopologySelectorTerm{";
    foreach (var (_, f) in range(@this.AllowedTopologies)) {
        repeatedStringForAllowedTopologies += fmt.Sprintf("%v"u8, f) + ","u8;
    }
    repeatedStringForAllowedTopologies += "}"u8;
    var keysForParameters = new slice<@string>(0, len(@this.Parameters));
    foreach (var (k, _) in @this.Parameters) {
        keysForParameters = append(keysForParameters, k);
    }
    sort.Strings(keysForParameters);
    @string mapStringForParameters = "map[string]string{";
    foreach (var (_, k) in range(keysForParameters)) {
        mapStringForParameters += fmt.Sprintf("%v: %v,"u8, k, @this.Parameters[k]);
    }
    mapStringForParameters += "}"u8;
    @string s = strings.Join(slice<@string>([@"&StorageClass{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Provisioner:"u8 + fmt.Sprintf("%v"u8, @this.Provisioner) + @","u8,
        @"Parameters:"u8 + mapStringForParameters + @","u8,
        @"ReclaimPolicy:"u8 + valueToStringGenerated(@this.ReclaimPolicy.OrTypedNil()) + @","u8,
        @"MountOptions:"u8 + fmt.Sprintf("%v"u8, @this.MountOptions) + @","u8,
        @"AllowVolumeExpansion:"u8 + valueToStringGenerated(@this.AllowVolumeExpansion.OrTypedNil()) + @","u8,
        @"VolumeBindingMode:"u8 + valueToStringGenerated(@this.VolumeBindingMode.OrTypedNil()) + @","u8,
        @"AllowedTopologies:"u8 + repeatedStringForAllowedTopologies + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageClassList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]StorageClass{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new StorageClass(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "StorageClass", "StorageClass", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&StorageClassList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageHealth> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForHealthConditions = "[]StorageHealthCondition{";
    foreach (var (_, vᴛ1) in range(@this.HealthConditions)) {
        ref var f = ref heap(new StorageHealthCondition(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForHealthConditions += strings.Replace(strings.Replace(Ꮡf.String(), "StorageHealthCondition", "StorageHealthCondition", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForHealthConditions += "}"u8;
    @string s = strings.Join(slice<@string>([@"&StorageHealth{",
        @"Name:"u8 + fmt.Sprintf("%v"u8, @this.Name) + @","u8,
        @"HealthConditions:"u8 + repeatedStringForHealthConditions + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<StorageHealthCondition> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&StorageHealthCondition{",
        @"Status:"u8 + fmt.Sprintf("%v"u8, @this.Status) + @","u8,
        @"Reason:"u8 + fmt.Sprintf("%v"u8, @this.Reason) + @","u8,
        @"Message:"u8 + fmt.Sprintf("%v"u8, @this.Message) + @","u8,
        @"AccessMode:"u8 + valueToStringGenerated(@this.AccessMode.OrTypedNil()) + @","u8,
        @"VolumeMode:"u8 + valueToStringGenerated(@this.VolumeMode.OrTypedNil()) + @","u8,
        @"LastTransitionTime:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.LastTransitionTime), "Time", "v1.Time", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<TokenRequest> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&TokenRequest{",
        @"Audience:"u8 + fmt.Sprintf("%v"u8, @this.Audience) + @","u8,
        @"ExpirationSeconds:"u8 + valueToStringGenerated(@this.ExpirationSeconds.OrTypedNil()) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeAttachment> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&VolumeAttachment{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "VolumeAttachmentSpec", "VolumeAttachmentSpec", 1), @"&", @"", 1) + @","u8,
        @"Status:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑStatus.String(), "VolumeAttachmentStatus", "VolumeAttachmentStatus", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeAttachmentList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]VolumeAttachment{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new VolumeAttachment(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "VolumeAttachment", "VolumeAttachment", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&VolumeAttachmentList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeAttachmentSource> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&VolumeAttachmentSource{",
        @"PersistentVolumeName:"u8 + valueToStringGenerated(@this.PersistentVolumeName.OrTypedNil()) + @","u8,
        @"InlineVolumeSpec:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.InlineVolumeSpec.OrTypedNil()), "PersistentVolumeSpec", "v11.PersistentVolumeSpec", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeAttachmentSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&VolumeAttachmentSpec{",
        @"Attacher:"u8 + fmt.Sprintf("%v"u8, @this.Attacher) + @","u8,
        @"Source:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSource.String(), "VolumeAttachmentSource", "VolumeAttachmentSource", 1), @"&", @"", 1) + @","u8,
        @"NodeName:"u8 + fmt.Sprintf("%v"u8, @this.NodeName) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeAttachmentStatus> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    var keysForAttachmentMetadata = new slice<@string>(0, len(@this.AttachmentMetadata));
    foreach (var (k, _) in @this.AttachmentMetadata) {
        keysForAttachmentMetadata = append(keysForAttachmentMetadata, k);
    }
    sort.Strings(keysForAttachmentMetadata);
    @string mapStringForAttachmentMetadata = "map[string]string{";
    foreach (var (_, k) in range(keysForAttachmentMetadata)) {
        mapStringForAttachmentMetadata += fmt.Sprintf("%v: %v,"u8, k, @this.AttachmentMetadata[k]);
    }
    mapStringForAttachmentMetadata += "}"u8;
    @string s = strings.Join(slice<@string>([@"&VolumeAttachmentStatus{",
        @"Attached:"u8 + fmt.Sprintf("%v"u8, @this.Attached) + @","u8,
        @"AttachmentMetadata:"u8 + mapStringForAttachmentMetadata + @","u8,
        @"AttachError:"u8 + strings.Replace(@this.AttachError.String(), "VolumeError", "VolumeError", 1) + @","u8,
        @"DetachError:"u8 + strings.Replace(@this.DetachError.String(), "VolumeError", "VolumeError", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeAttributesClass> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    var keysForParameters = new slice<@string>(0, len(@this.Parameters));
    foreach (var (k, _) in @this.Parameters) {
        keysForParameters = append(keysForParameters, k);
    }
    sort.Strings(keysForParameters);
    @string mapStringForParameters = "map[string]string{";
    foreach (var (_, k) in range(keysForParameters)) {
        mapStringForParameters += fmt.Sprintf("%v: %v,"u8, k, @this.Parameters[k]);
    }
    mapStringForParameters += "}"u8;
    @string s = strings.Join(slice<@string>([@"&VolumeAttributesClass{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"DriverName:"u8 + fmt.Sprintf("%v"u8, @this.DriverName) + @","u8,
        @"Parameters:"u8 + mapStringForParameters + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeAttributesClassList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]VolumeAttributesClass{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new VolumeAttributesClass(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "VolumeAttributesClass", "VolumeAttributesClass", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&VolumeAttributesClassList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeError> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&VolumeError{",
        @"Time:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.Time), "Time", "v1.Time", 1), @"&", @"", 1) + @","u8,
        @"Message:"u8 + fmt.Sprintf("%v"u8, @this.Message) + @","u8,
        @"ErrorCode:"u8 + valueToStringGenerated(@this.ErrorCode.OrTypedNil()) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<VolumeNodeResources> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&VolumeNodeResources{",
        @"Count:"u8 + valueToStringGenerated(@this.Count.OrTypedNil()) + @","u8,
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
internal static error Unmarshal⁔(/*this*/ ref CSIDriver m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSIDriver: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSIDriver: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref CSIDriverList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSIDriverList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSIDriverList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new CSIDriver());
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
internal static error Unmarshal⁔(/*this*/ ref CSIDriverSpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSIDriverSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSIDriverSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field AttachRequired"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var bΔ11 = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(bΔ11 & 0x7F))).Lsh(shift));
                if (bΔ11 < 0x80) {
                    break;
                }
            }
            ref var b = ref heap<bool>((bool)(v != 0), out var Ꮡb);
            m.AttachRequired = Ꮡb;
            break;
        }
        case 2: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field PodInfoOnMount"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var bΔ1 = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(bΔ1 & 0x7F))).Lsh(shift));
                if (bΔ1 < 0x80) {
                    break;
                }
            }
            ref var b = ref heap<bool>((bool)(v != 0), out var Ꮡb);
            m.PodInfoOnMount = Ꮡb;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field VolumeLifecycleModes"u8, wireType);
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
            m.VolumeLifecycleModes = append(m.VolumeLifecycleModes, (VolumeLifecycleMode)(dAtA.slice(iNdEx, postIndex)));
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field StorageCapacity"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var bΔ1 = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(bΔ1 & 0x7F))).Lsh(shift));
                if (bΔ1 < 0x80) {
                    break;
                }
            }
            ref var b = ref heap<bool>((bool)(v != 0), out var Ꮡb);
            m.StorageCapacity = Ꮡb;
            break;
        }
        case 5: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field FSGroupPolicy"u8, wireType);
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
            ref var s = ref heap<FSGroupPolicy>((FSGroupPolicy)(dAtA.slice(iNdEx, postIndex)), out var Ꮡs);
            m.FSGroupPolicy = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 6: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field TokenRequests"u8, wireType);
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
            m.TokenRequests = append(m.TokenRequests, new TokenRequest());
            {
                var err = m.TokenRequests[len(m.TokenRequests) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 7: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field RequiresRepublish"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var bΔ1 = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(bΔ1 & 0x7F))).Lsh(shift));
                if (bΔ1 < 0x80) {
                    break;
                }
            }
            ref var b = ref heap<bool>((bool)(v != 0), out var Ꮡb);
            m.RequiresRepublish = Ꮡb;
            break;
        }
        case 8: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field SELinuxMount"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var bΔ1 = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(bΔ1 & 0x7F))).Lsh(shift));
                if (bΔ1 < 0x80) {
                    break;
                }
            }
            ref var b = ref heap<bool>((bool)(v != 0), out var Ꮡb);
            m.SELinuxMount = Ꮡb;
            break;
        }
        case 9: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field NodeAllocatableUpdatePeriodSeconds"u8, wireType);
            }
            ref var v = ref heap(new int64(), out var Ꮡv);
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                v |= (int64)(((int64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            m.NodeAllocatableUpdatePeriodSeconds = Ꮡv;
            break;
        }
        case 10: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field ServiceAccountTokenInSecrets"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var bΔ1 = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(bΔ1 & 0x7F))).Lsh(shift));
                if (bΔ1 < 0x80) {
                    break;
                }
            }
            ref var b = ref heap<bool>((bool)(v != 0), out var Ꮡb);
            m.ServiceAccountTokenInSecrets = Ꮡb;
            break;
        }
        case 11: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field PreventPodSchedulingIfMissing"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var bΔ1 = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(bΔ1 & 0x7F))).Lsh(shift));
                if (bΔ1 < 0x80) {
                    break;
                }
            }
            ref var b = ref heap<bool>((bool)(v != 0), out var Ꮡb);
            m.PreventPodSchedulingIfMissing = Ꮡb;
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
internal static error Unmarshal⁔(/*this*/ ref CSINode m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSINode: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSINode: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref CSINodeDriver m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSINodeDriver: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSINodeDriver: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Name"u8, wireType);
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
            m.Name = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field NodeID"u8, wireType);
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
            m.NodeID = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field TopologyKeys"u8, wireType);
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
            m.TopologyKeys = append(m.TopologyKeys, (@string)(dAtA.slice(iNdEx, postIndex)));
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Allocatable"u8, wireType);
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
            if (m.Allocatable == nil) {
                m.Allocatable = Ꮡ(new VolumeNodeResources());
            }
            {
                var err = m.Allocatable.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref CSINodeList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSINodeList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSINodeList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new CSINode());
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
internal static error Unmarshal⁔(/*this*/ ref CSINodeSpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSINodeSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSINodeSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Drivers"u8, wireType);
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
            m.Drivers = append(m.Drivers, new CSINodeDriver());
            {
                var err = m.Drivers[len(m.Drivers) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref CSINodeStatus m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSINodeStatus: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSINodeStatus: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field StorageHealth"u8, wireType);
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
            m.StorageHealth = append(m.StorageHealth, new StorageHealth());
            {
                var err = m.StorageHealth[len(m.StorageHealth) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref CSIStorageCapacity m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSIStorageCapacity: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSIStorageCapacity: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
                return fmt.Errorf("proto: wrong wireType = %d for field NodeTopology"u8, wireType);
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
            if (m.NodeTopology == nil) {
                m.NodeTopology = Ꮡ(new v1.LabelSelector());
            }
            {
                var err = m.NodeTopology.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field StorageClassName"u8, wireType);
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
            m.StorageClassName = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Capacity"u8, wireType);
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
            if (m.Capacity == nil) {
                m.Capacity = Ꮡ(new resource.Quantity());
            }
            {
                var err = m.Capacity.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 5: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field MaximumVolumeSize"u8, wireType);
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
            if (m.MaximumVolumeSize == nil) {
                m.MaximumVolumeSize = Ꮡ(new resource.Quantity());
            }
            {
                var err = m.MaximumVolumeSize.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref CSIStorageCapacityList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: CSIStorageCapacityList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: CSIStorageCapacityList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new CSIStorageCapacity());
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
internal static error Unmarshal⁔(/*this*/ ref StorageClass m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: StorageClass: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageClass: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
                return fmt.Errorf("proto: wrong wireType = %d for field Provisioner"u8, wireType);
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
            m.Provisioner = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Parameters"u8, wireType);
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
            if (m.Parameters == nil) {
                m.Parameters = new map<@string, @string>();
            }
            @string mapkey = default;
            @string mapvalue = default;
            while (iNdEx < postIndex) {
                nint entryPreIndex = iNdEx;
                uint64 wireΔ2 = default;
                for (nuint shift = (nuint)0; ; shift += 7) {
                    if (shift >= 64) {
                        return ErrIntOverflowGenerated;
                    }
                    if (iNdEx >= l) {
                        return io.ErrUnexpectedEOF;
                    }
                    var b = dAtA[iNdEx];
                    iNdEx++;
                    wireΔ2 |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                    if (b < 0x80) {
                        break;
                    }
                }
                var fieldNumΔ2 = (int32)(wireΔ2 >> 3);
                if (fieldNumΔ2 == 1) {
                    uint64 stringLenmapkey = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapkey |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapkey = (nint)stringLenmapkey;
                    if (intStringLenmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapkey = iNdEx + intStringLenmapkey;
                    if (postStringIndexmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapkey > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapkey = (@string)(dAtA.slice(iNdEx, postStringIndexmapkey));
                    iNdEx = postStringIndexmapkey;
                } else if (fieldNumΔ2 == 2) {
                    uint64 stringLenmapvalue = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapvalue |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapvalue = (nint)stringLenmapvalue;
                    if (intStringLenmapvalue < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapvalue = iNdEx + intStringLenmapvalue;
                    if (postStringIndexmapvalue < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapvalue > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapvalue = (@string)(dAtA.slice(iNdEx, postStringIndexmapvalue));
                    iNdEx = postStringIndexmapvalue;
                } else {
                    iNdEx = entryPreIndex;
                    var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
                    if (err != nil) {
                        return err;
                    }
                    if ((skippy < 0) || (iNdEx + skippy) < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if ((iNdEx + skippy) > postIndex) {
                        return io.ErrUnexpectedEOF;
                    }
                    iNdEx += skippy;
                }
            }
            m.Parameters[mapkey] = mapvalue;
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field ReclaimPolicy"u8, wireType);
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
            ref var s = ref heap<v11.PersistentVolumeReclaimPolicy>((v11.PersistentVolumeReclaimPolicy)(dAtA.slice(iNdEx, postIndex)), out var Ꮡs);
            m.ReclaimPolicy = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 5: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field MountOptions"u8, wireType);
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
            m.MountOptions = append(m.MountOptions, (@string)(dAtA.slice(iNdEx, postIndex)));
            iNdEx = postIndex;
            break;
        }
        case 6: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field AllowVolumeExpansion"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var bΔ1 = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(bΔ1 & 0x7F))).Lsh(shift));
                if (bΔ1 < 0x80) {
                    break;
                }
            }
            ref var b = ref heap<bool>((bool)(v != 0), out var Ꮡb);
            m.AllowVolumeExpansion = Ꮡb;
            break;
        }
        case 7: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field VolumeBindingMode"u8, wireType);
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
            ref var s = ref heap<VolumeBindingMode>((VolumeBindingMode)(dAtA.slice(iNdEx, postIndex)), out var Ꮡs);
            m.VolumeBindingMode = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 8: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field AllowedTopologies"u8, wireType);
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
            m.AllowedTopologies = append(m.AllowedTopologies, new v11.TopologySelectorTerm());
            {
                var err = m.AllowedTopologies[len(m.AllowedTopologies) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref StorageClassList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: StorageClassList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageClassList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new StorageClass());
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
internal static error Unmarshal⁔(/*this*/ ref StorageHealth m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: StorageHealth: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageHealth: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Name"u8, wireType);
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
            m.Name = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field HealthConditions"u8, wireType);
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
            m.HealthConditions = append(m.HealthConditions, new StorageHealthCondition());
            {
                var err = m.HealthConditions[len(m.HealthConditions) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref StorageHealthCondition m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: StorageHealthCondition: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: StorageHealthCondition: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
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
            m.Status = (StorageHealthStatusType)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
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
        case 3: {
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
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field AccessMode"u8, wireType);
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
            ref var s = ref heap<v11.PersistentVolumeAccessMode>((v11.PersistentVolumeAccessMode)(dAtA.slice(iNdEx, postIndex)), out var Ꮡs);
            m.AccessMode = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 5: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field VolumeMode"u8, wireType);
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
            ref var s = ref heap<v11.PersistentVolumeMode>((v11.PersistentVolumeMode)(dAtA.slice(iNdEx, postIndex)), out var Ꮡs);
            m.VolumeMode = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 6: {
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
internal static error Unmarshal⁔(/*this*/ ref TokenRequest m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: TokenRequest: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: TokenRequest: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Audience"u8, wireType);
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
            m.Audience = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field ExpirationSeconds"u8, wireType);
            }
            ref var v = ref heap(new int64(), out var Ꮡv);
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                v |= (int64)(((int64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            m.ExpirationSeconds = Ꮡv;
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
internal static error Unmarshal⁔(/*this*/ ref VolumeAttachment m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeAttachment: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeAttachment: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref VolumeAttachmentList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeAttachmentList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeAttachmentList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new VolumeAttachment());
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
internal static error Unmarshal⁔(/*this*/ ref VolumeAttachmentSource m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeAttachmentSource: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeAttachmentSource: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field PersistentVolumeName"u8, wireType);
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
            m.PersistentVolumeName = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field InlineVolumeSpec"u8, wireType);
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
            if (m.InlineVolumeSpec == nil) {
                m.InlineVolumeSpec = Ꮡ(new v11.PersistentVolumeSpec());
            }
            {
                var err = m.InlineVolumeSpec.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref VolumeAttachmentSpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeAttachmentSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeAttachmentSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Attacher"u8, wireType);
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
            m.Attacher = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Source"u8, wireType);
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
                var err = m.Source.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field NodeName"u8, wireType);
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
            m.NodeName = (@string)(dAtA.slice(iNdEx, postIndex));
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
internal static error Unmarshal⁔(/*this*/ ref VolumeAttachmentStatus m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeAttachmentStatus: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeAttachmentStatus: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field Attached"u8, wireType);
            }
            nint v = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                v |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            m.Attached = (bool)(v != 0);
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field AttachmentMetadata"u8, wireType);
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
            if (m.AttachmentMetadata == nil) {
                m.AttachmentMetadata = new map<@string, @string>();
            }
            @string mapkey = default;
            @string mapvalue = default;
            while (iNdEx < postIndex) {
                nint entryPreIndex = iNdEx;
                uint64 wireΔ2 = default;
                for (nuint shift = (nuint)0; ; shift += 7) {
                    if (shift >= 64) {
                        return ErrIntOverflowGenerated;
                    }
                    if (iNdEx >= l) {
                        return io.ErrUnexpectedEOF;
                    }
                    var b = dAtA[iNdEx];
                    iNdEx++;
                    wireΔ2 |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                    if (b < 0x80) {
                        break;
                    }
                }
                var fieldNumΔ2 = (int32)(wireΔ2 >> 3);
                if (fieldNumΔ2 == 1) {
                    uint64 stringLenmapkey = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapkey |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapkey = (nint)stringLenmapkey;
                    if (intStringLenmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapkey = iNdEx + intStringLenmapkey;
                    if (postStringIndexmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapkey > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapkey = (@string)(dAtA.slice(iNdEx, postStringIndexmapkey));
                    iNdEx = postStringIndexmapkey;
                } else if (fieldNumΔ2 == 2) {
                    uint64 stringLenmapvalue = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapvalue |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapvalue = (nint)stringLenmapvalue;
                    if (intStringLenmapvalue < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapvalue = iNdEx + intStringLenmapvalue;
                    if (postStringIndexmapvalue < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapvalue > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapvalue = (@string)(dAtA.slice(iNdEx, postStringIndexmapvalue));
                    iNdEx = postStringIndexmapvalue;
                } else {
                    iNdEx = entryPreIndex;
                    var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
                    if (err != nil) {
                        return err;
                    }
                    if ((skippy < 0) || (iNdEx + skippy) < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if ((iNdEx + skippy) > postIndex) {
                        return io.ErrUnexpectedEOF;
                    }
                    iNdEx += skippy;
                }
            }
            m.AttachmentMetadata[mapkey] = mapvalue;
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field AttachError"u8, wireType);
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
            if (m.AttachError == nil) {
                m.AttachError = Ꮡ(new VolumeError());
            }
            {
                var err = m.AttachError.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field DetachError"u8, wireType);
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
            if (m.DetachError == nil) {
                m.DetachError = Ꮡ(new VolumeError());
            }
            {
                var err = m.DetachError.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref VolumeAttributesClass m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeAttributesClass: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeAttributesClass: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
                return fmt.Errorf("proto: wrong wireType = %d for field DriverName"u8, wireType);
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
            m.DriverName = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Parameters"u8, wireType);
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
            if (m.Parameters == nil) {
                m.Parameters = new map<@string, @string>();
            }
            @string mapkey = default;
            @string mapvalue = default;
            while (iNdEx < postIndex) {
                nint entryPreIndex = iNdEx;
                uint64 wireΔ2 = default;
                for (nuint shift = (nuint)0; ; shift += 7) {
                    if (shift >= 64) {
                        return ErrIntOverflowGenerated;
                    }
                    if (iNdEx >= l) {
                        return io.ErrUnexpectedEOF;
                    }
                    var b = dAtA[iNdEx];
                    iNdEx++;
                    wireΔ2 |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                    if (b < 0x80) {
                        break;
                    }
                }
                var fieldNumΔ2 = (int32)(wireΔ2 >> 3);
                if (fieldNumΔ2 == 1) {
                    uint64 stringLenmapkey = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapkey |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapkey = (nint)stringLenmapkey;
                    if (intStringLenmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapkey = iNdEx + intStringLenmapkey;
                    if (postStringIndexmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapkey > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapkey = (@string)(dAtA.slice(iNdEx, postStringIndexmapkey));
                    iNdEx = postStringIndexmapkey;
                } else if (fieldNumΔ2 == 2) {
                    uint64 stringLenmapvalue = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapvalue |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapvalue = (nint)stringLenmapvalue;
                    if (intStringLenmapvalue < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapvalue = iNdEx + intStringLenmapvalue;
                    if (postStringIndexmapvalue < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapvalue > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapvalue = (@string)(dAtA.slice(iNdEx, postStringIndexmapvalue));
                    iNdEx = postStringIndexmapvalue;
                } else {
                    iNdEx = entryPreIndex;
                    var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
                    if (err != nil) {
                        return err;
                    }
                    if ((skippy < 0) || (iNdEx + skippy) < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if ((iNdEx + skippy) > postIndex) {
                        return io.ErrUnexpectedEOF;
                    }
                    iNdEx += skippy;
                }
            }
            m.Parameters[mapkey] = mapvalue;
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
internal static error Unmarshal⁔(/*this*/ ref VolumeAttributesClassList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeAttributesClassList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeAttributesClassList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new VolumeAttributesClass());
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
internal static error Unmarshal⁔(/*this*/ ref VolumeError m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeError: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeError: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Time"u8, wireType);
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
                var err = m.Time.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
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
        case 3: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field ErrorCode"u8, wireType);
            }
            ref var v = ref heap(new int32(), out var Ꮡv);
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                v |= (int32)(((int32)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            m.ErrorCode = Ꮡv;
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
internal static error Unmarshal⁔(/*this*/ ref VolumeNodeResources m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: VolumeNodeResources: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: VolumeNodeResources: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field Count"u8, wireType);
            }
            ref var v = ref heap(new int32(), out var Ꮡv);
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                v |= (int32)(((int32)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            m.Count = Ꮡv;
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

} // end v1beta1_package
