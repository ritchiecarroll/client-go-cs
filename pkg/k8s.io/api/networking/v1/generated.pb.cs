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

namespace go.k8s.io.api.networking;

using fmt = fmt_package;
using io = io_package;
using k8s_io_api_core_v1 = global::go.k8s.io.api.core.v1_package;
using v11 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using math_bits = math.bits_package;
using reflect = reflect_package;
using strings = strings_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;

partial class v1_package {

internal static void Reset⁔(/*this*/ ref HTTPIngressPath m) { m = new HTTPIngressPath(); }

internal static void Reset⁔(/*this*/ ref HTTPIngressRuleValue m) { m = new HTTPIngressRuleValue(); }

internal static void Reset⁔(/*this*/ ref IPAddress m) { m = new IPAddress(); }

internal static void Reset⁔(/*this*/ ref IPAddressList m) { m = new IPAddressList(); }

internal static void Reset⁔(/*this*/ ref IPAddressSpec m) { m = new IPAddressSpec(); }

internal static void Reset⁔(/*this*/ ref IPBlock m) { m = new IPBlock(); }

internal static void Reset⁔(/*this*/ ref Ingress m) { m = new Ingress(); }

internal static void Reset⁔(/*this*/ ref IngressBackend m) { m = new IngressBackend(); }

internal static void Reset⁔(/*this*/ ref IngressClass m) { m = new IngressClass(); }

internal static void Reset⁔(/*this*/ ref IngressClassList m) { m = new IngressClassList(); }

internal static void Reset⁔(/*this*/ ref IngressClassParametersReference m) { m = new IngressClassParametersReference(); }

internal static void Reset⁔(/*this*/ ref IngressClassSpec m) { m = new IngressClassSpec(); }

internal static void Reset⁔(/*this*/ ref IngressList m) { m = new IngressList(); }

internal static void Reset⁔(/*this*/ ref IngressLoadBalancerIngress m) { m = new IngressLoadBalancerIngress(); }

internal static void Reset⁔(/*this*/ ref IngressLoadBalancerStatus m) { m = new IngressLoadBalancerStatus(); }

internal static void Reset⁔(/*this*/ ref IngressPortStatus m) { m = new IngressPortStatus(); }

internal static void Reset⁔(/*this*/ ref IngressRule m) { m = new IngressRule(); }

internal static void Reset⁔(/*this*/ ref IngressRuleValue m) { m = new IngressRuleValue(); }

internal static void Reset⁔(/*this*/ ref IngressServiceBackend m) { m = new IngressServiceBackend(); }

internal static void Reset⁔(/*this*/ ref IngressSpec m) { m = new IngressSpec(); }

internal static void Reset⁔(/*this*/ ref IngressStatus m) { m = new IngressStatus(); }

internal static void Reset⁔(/*this*/ ref IngressTLS m) { m = new IngressTLS(); }

internal static void Reset⁔(/*this*/ ref NetworkPolicy m) { m = new NetworkPolicy(); }

internal static void Reset⁔(/*this*/ ref NetworkPolicyEgressRule m) { m = new NetworkPolicyEgressRule(); }

internal static void Reset⁔(/*this*/ ref NetworkPolicyIngressRule m) { m = new NetworkPolicyIngressRule(); }

internal static void Reset⁔(/*this*/ ref NetworkPolicyList m) { m = new NetworkPolicyList(); }

internal static void Reset⁔(/*this*/ ref NetworkPolicyPeer m) { m = new NetworkPolicyPeer(); }

internal static void Reset⁔(/*this*/ ref NetworkPolicyPort m) { m = new NetworkPolicyPort(); }

internal static void Reset⁔(/*this*/ ref NetworkPolicySpec m) { m = new NetworkPolicySpec(); }

internal static void Reset⁔(/*this*/ ref ParentReference m) { m = new ParentReference(); }

internal static void Reset⁔(/*this*/ ref ServiceBackendPort m) { m = new ServiceBackendPort(); }

internal static void Reset⁔(/*this*/ ref ServiceCIDR m) { m = new ServiceCIDR(); }

internal static void Reset⁔(/*this*/ ref ServiceCIDRList m) { m = new ServiceCIDRList(); }

internal static void Reset⁔(/*this*/ ref ServiceCIDRSpec m) { m = new ServiceCIDRSpec(); }

internal static void Reset⁔(/*this*/ ref ServiceCIDRStatus m) { m = new ServiceCIDRStatus(); }

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<HTTPIngressPath> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<HTTPIngressPath> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref HTTPIngressPath m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.PathType != nil) {
        i -= len(m.PathType.Value);
        copy(dAtA.slice(i), m.PathType.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.PathType.Value));
        i--;
        dAtA[i] = 0x1a;
    }
    {
        var (size, err) = m.Backend.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x12;
    i -= len(m.Path);
    copy(dAtA.slice(i), m.Path);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Path));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<HTTPIngressRuleValue> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<HTTPIngressRuleValue> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref HTTPIngressRuleValue m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Paths) > 0) {
        for (nint iNdEx = len(m.Paths) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Paths[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IPAddress> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IPAddress> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<IPAddress> Ꮡm, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IPAddressList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IPAddressList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IPAddressList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IPAddressSpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IPAddressSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IPAddressSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.ParentRef != nil) {
        {
            var (size, err) = m.ParentRef.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0xa;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IPBlock> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IPBlock> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IPBlock m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Except) > 0) {
        for (nint iNdEx = len(m.Except) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.Except[iNdEx]);
            copy(dAtA.slice(i), m.Except[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Except[iNdEx]));
            i--;
            dAtA[i] = 0x12;
        }
    }
    i -= len(m.CIDR);
    copy(dAtA.slice(i), m.CIDR);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.CIDR));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<Ingress> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<Ingress> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<Ingress> Ꮡm, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressBackend> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressBackend> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressBackend m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.Service != nil) {
        {
            var (size, err) = m.Service.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x22;
    }
    if (m.Resource != nil) {
        {
            var (size, err) = m.Resource.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x1a;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressClass> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressClass> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<IngressClass> Ꮡm, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressClassList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressClassList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressClassList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressClassParametersReference> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressClassParametersReference> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressClassParametersReference m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.Namespace != nil) {
        i -= len(m.Namespace.Value);
        copy(dAtA.slice(i), m.Namespace.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Namespace.Value));
        i--;
        dAtA[i] = 0x2a;
    }
    if (m.Scope != nil) {
        i -= len(m.Scope.Value);
        copy(dAtA.slice(i), m.Scope.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Scope.Value));
        i--;
        dAtA[i] = 0x22;
    }
    i -= len(m.Name);
    copy(dAtA.slice(i), m.Name);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Name));
    i--;
    dAtA[i] = 0x1a;
    i -= len(m.Kind);
    copy(dAtA.slice(i), m.Kind);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Kind));
    i--;
    dAtA[i] = 0x12;
    if (m.APIGroup != nil) {
        i -= len(m.APIGroup.Value);
        copy(dAtA.slice(i), m.APIGroup.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.APIGroup.Value));
        i--;
        dAtA[i] = 0xa;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressClassSpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressClassSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressClassSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.Parameters != nil) {
        {
            var (size, err) = m.Parameters.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x12;
    }
    i -= len(m.Controller);
    copy(dAtA.slice(i), m.Controller);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Controller));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressLoadBalancerIngress> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressLoadBalancerIngress> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressLoadBalancerIngress m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Ports) > 0) {
        for (nint iNdEx = len(m.Ports) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Ports[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0x22;
        }
    }
    i -= len(m.Hostname);
    copy(dAtA.slice(i), m.Hostname);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Hostname));
    i--;
    dAtA[i] = 0x12;
    i -= len(m.IP);
    copy(dAtA.slice(i), m.IP);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.IP));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressLoadBalancerStatus> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressLoadBalancerStatus> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressLoadBalancerStatus m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Ingress) > 0) {
        for (nint iNdEx = len(m.Ingress) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Ingress[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressPortStatus> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressPortStatus> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressPortStatus m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.Error != nil) {
        i -= len(m.Error.Value);
        copy(dAtA.slice(i), m.Error.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Error.Value));
        i--;
        dAtA[i] = 0x1a;
    }
    i -= len(m.Protocol);
    copy(dAtA.slice(i), m.Protocol);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Protocol));
    i--;
    dAtA[i] = 0x12;
    i = encodeVarintGenerated(dAtA, i, (uint64)m.Port);
    i--;
    dAtA[i] = 0x8;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressRule> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressRule> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressRule m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    {
        var (size, err) = m.IngressRuleValue.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x12;
    i -= len(m.Host);
    copy(dAtA.slice(i), m.Host);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Host));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressRuleValue> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressRuleValue> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressRuleValue m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.HTTP != nil) {
        {
            var (size, err) = m.HTTP.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0xa;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressServiceBackend> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressServiceBackend> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressServiceBackend m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    {
        var (size, err) = m.Port.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x12;
    i -= len(m.Name);
    copy(dAtA.slice(i), m.Name);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Name));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressSpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.IngressClassName != nil) {
        i -= len(m.IngressClassName.Value);
        copy(dAtA.slice(i), m.IngressClassName.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.IngressClassName.Value));
        i--;
        dAtA[i] = 0x22;
    }
    if (len(m.Rules) > 0) {
        for (nint iNdEx = len(m.Rules) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Rules[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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
    if (len(m.TLS) > 0) {
        for (nint iNdEx = len(m.TLS) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.TLS[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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
    if (m.DefaultBackend != nil) {
        {
            var (size, err) = m.DefaultBackend.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0xa;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressStatus> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressStatus> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressStatus m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    {
        var (size, err) = m.LoadBalancer.MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<IngressTLS> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<IngressTLS> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref IngressTLS m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    i -= len(m.SecretName);
    copy(dAtA.slice(i), m.SecretName);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.SecretName));
    i--;
    dAtA[i] = 0x12;
    if (len(m.Hosts) > 0) {
        for (nint iNdEx = len(m.Hosts) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.Hosts[iNdEx]);
            copy(dAtA.slice(i), m.Hosts[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Hosts[iNdEx]));
            i--;
            dAtA[i] = 0xa;
        }
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<NetworkPolicy> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<NetworkPolicy> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<NetworkPolicy> Ꮡm, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<NetworkPolicyEgressRule> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<NetworkPolicyEgressRule> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref NetworkPolicyEgressRule m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.To) > 0) {
        for (nint iNdEx = len(m.To) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.To[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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
    if (len(m.Ports) > 0) {
        for (nint iNdEx = len(m.Ports) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Ports[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<NetworkPolicyIngressRule> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<NetworkPolicyIngressRule> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref NetworkPolicyIngressRule m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.From) > 0) {
        for (nint iNdEx = len(m.From) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.From[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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
    if (len(m.Ports) > 0) {
        for (nint iNdEx = len(m.Ports) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Ports[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<NetworkPolicyList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<NetworkPolicyList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref NetworkPolicyList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<NetworkPolicyPeer> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<NetworkPolicyPeer> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref NetworkPolicyPeer m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.IPBlock != nil) {
        {
            var (size, err) = m.IPBlock.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x1a;
    }
    if (m.NamespaceSelector != nil) {
        {
            var (size, err) = m.NamespaceSelector.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x12;
    }
    if (m.PodSelector != nil) {
        {
            var (size, err) = m.PodSelector.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0xa;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<NetworkPolicyPort> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<NetworkPolicyPort> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref NetworkPolicyPort m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.EndPort != nil) {
        i = encodeVarintGenerated(dAtA, i, (uint64)(m.EndPort.Value));
        i--;
        dAtA[i] = 0x18;
    }
    if (m.Port != nil) {
        {
            var (size, err) = m.Port.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x12;
    }
    if (m.Protocol != nil) {
        i -= len(m.Protocol.Value);
        copy(dAtA.slice(i), m.Protocol.Value);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Protocol.Value));
        i--;
        dAtA[i] = 0xa;
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<NetworkPolicySpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<NetworkPolicySpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref NetworkPolicySpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.PolicyTypes) > 0) {
        for (nint iNdEx = len(m.PolicyTypes) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.PolicyTypes[iNdEx]);
            copy(dAtA.slice(i), m.PolicyTypes[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.PolicyTypes[iNdEx]));
            i--;
            dAtA[i] = 0x22;
        }
    }
    if (len(m.Egress) > 0) {
        for (nint iNdEx = len(m.Egress) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Egress[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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
    if (len(m.Ingress) > 0) {
        for (nint iNdEx = len(m.Ingress) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Ingress[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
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
        var (size, err) = m.PodSelector.MarshalToSizedBuffer(dAtA.slice(0, i));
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<ParentReference> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<ParentReference> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref ParentReference m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    i -= len(m.Name);
    copy(dAtA.slice(i), m.Name);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Name));
    i--;
    dAtA[i] = 0x22;
    i -= len(m.Namespace);
    copy(dAtA.slice(i), m.Namespace);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Namespace));
    i--;
    dAtA[i] = 0x1a;
    i -= len(m.Resource);
    copy(dAtA.slice(i), m.Resource);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Resource));
    i--;
    dAtA[i] = 0x12;
    i -= len(m.Group);
    copy(dAtA.slice(i), m.Group);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Group));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<ServiceBackendPort> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<ServiceBackendPort> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref ServiceBackendPort m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    i = encodeVarintGenerated(dAtA, i, (uint64)m.Number);
    i--;
    dAtA[i] = 0x10;
    i -= len(m.Name);
    copy(dAtA.slice(i), m.Name);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Name));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<ServiceCIDR> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<ServiceCIDR> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<ServiceCIDR> Ꮡm, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<ServiceCIDRList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<ServiceCIDRList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref ServiceCIDRList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<ServiceCIDRSpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<ServiceCIDRSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref ServiceCIDRSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.CIDRs) > 0) {
        for (nint iNdEx = len(m.CIDRs) - 1; iNdEx >= 0; iNdEx--) {
            i -= len(m.CIDRs[iNdEx]);
            copy(dAtA.slice(i), m.CIDRs[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(m.CIDRs[iNdEx]));
            i--;
            dAtA[i] = 0xa;
        }
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<ServiceCIDRStatus> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<ServiceCIDRStatus> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref ServiceCIDRStatus m, slice<byte> dAtA) {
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
internal static nint /*n*/ Size⁔(/*this*/ ж<HTTPIngressPath> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Path);
    n += 1 + l + sovGenerated((uint64)l);
    l = Ꮡm.ᏑBackend.Size();
    n += 1 + l + sovGenerated((uint64)l);
    if (m.PathType != nil) {
        l = len(m.PathType.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<HTTPIngressRuleValue> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.Paths) > 0) {
        foreach (var (_, vᴛ1) in range(m.Paths)) {
            ref var e = ref heap(new HTTPIngressPath(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IPAddress> Ꮡm) {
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

internal static nint /*n*/ Size⁔(/*this*/ ж<IPAddressList> Ꮡm) {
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
            ref var e = ref heap(new IPAddress(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IPAddressSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.ParentRef != nil) {
        l = m.ParentRef.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IPBlock> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.CIDR);
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.Except) > 0) {
        foreach (var (_, s) in range(m.Except)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<Ingress> Ꮡm) {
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

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressBackend> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.Resource != nil) {
        l = m.Resource.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.Service != nil) {
        l = m.Service.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressClass> Ꮡm) {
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

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressClassList> Ꮡm) {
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
            ref var e = ref heap(new IngressClass(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressClassParametersReference> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.APIGroup != nil) {
        l = len(m.APIGroup.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    l = len(m.Kind);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Name);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.Scope != nil) {
        l = len(m.Scope.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.Namespace != nil) {
        l = len(m.Namespace.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressClassSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Controller);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.Parameters != nil) {
        l = m.Parameters.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressList> Ꮡm) {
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
            ref var e = ref heap(new Ingress(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressLoadBalancerIngress> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.IP);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Hostname);
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.Ports) > 0) {
        foreach (var (_, vᴛ1) in range(m.Ports)) {
            ref var e = ref heap(new IngressPortStatus(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressLoadBalancerStatus> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.Ingress) > 0) {
        foreach (var (_, vᴛ1) in range(m.Ingress)) {
            ref var e = ref heap(new IngressLoadBalancerIngress(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressPortStatus> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    n += 1 + sovGenerated((uint64)m.Port);
    l = len(m.Protocol);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.Error != nil) {
        l = len(m.Error.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressRule> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Host);
    n += 1 + l + sovGenerated((uint64)l);
    l = Ꮡm.ᏑIngressRuleValue.Size();
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressRuleValue> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.HTTP != nil) {
        l = m.HTTP.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressServiceBackend> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Name);
    n += 1 + l + sovGenerated((uint64)l);
    l = Ꮡm.ᏑPort.Size();
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.DefaultBackend != nil) {
        l = m.DefaultBackend.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (len(m.TLS) > 0) {
        foreach (var (_, vᴛ1) in range(m.TLS)) {
            ref var e = ref heap(new IngressTLS(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (len(m.Rules) > 0) {
        foreach (var (_, vᴛ2) in range(m.Rules)) {
            ref var e = ref heap(new IngressRule(), out var Ꮡe);
            e = vᴛ2;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (m.IngressClassName != nil) {
        l = len(m.IngressClassName.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressStatus> Ꮡm) {
    nint n = default;

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑLoadBalancer.Size();
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<IngressTLS> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.Hosts) > 0) {
        foreach (var (_, s) in range(m.Hosts)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    l = len(m.SecretName);
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<NetworkPolicy> Ꮡm) {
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

internal static nint /*n*/ Size⁔(/*this*/ ж<NetworkPolicyEgressRule> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.Ports) > 0) {
        foreach (var (_, vᴛ1) in range(m.Ports)) {
            ref var e = ref heap(new NetworkPolicyPort(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (len(m.To) > 0) {
        foreach (var (_, vᴛ2) in range(m.To)) {
            ref var e = ref heap(new NetworkPolicyPeer(), out var Ꮡe);
            e = vᴛ2;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<NetworkPolicyIngressRule> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.Ports) > 0) {
        foreach (var (_, vᴛ1) in range(m.Ports)) {
            ref var e = ref heap(new NetworkPolicyPort(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (len(m.From) > 0) {
        foreach (var (_, vᴛ2) in range(m.From)) {
            ref var e = ref heap(new NetworkPolicyPeer(), out var Ꮡe);
            e = vᴛ2;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<NetworkPolicyList> Ꮡm) {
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
            ref var e = ref heap(new NetworkPolicy(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<NetworkPolicyPeer> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.PodSelector != nil) {
        l = m.PodSelector.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.NamespaceSelector != nil) {
        l = m.NamespaceSelector.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.IPBlock != nil) {
        l = m.IPBlock.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<NetworkPolicyPort> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (m.Protocol != nil) {
        l = len(m.Protocol.Value);
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.Port != nil) {
        l = m.Port.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.EndPort != nil) {
        n += 1 + sovGenerated((uint64)(m.EndPort.Value));
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<NetworkPolicySpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑPodSelector.Size();
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.Ingress) > 0) {
        foreach (var (_, vᴛ1) in range(m.Ingress)) {
            ref var e = ref heap(new NetworkPolicyIngressRule(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (len(m.Egress) > 0) {
        foreach (var (_, vᴛ2) in range(m.Egress)) {
            ref var e = ref heap(new NetworkPolicyEgressRule(), out var Ꮡe);
            e = vᴛ2;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    if (len(m.PolicyTypes) > 0) {
        foreach (var (_, s) in range(m.PolicyTypes)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<ParentReference> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Group);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Resource);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Namespace);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Name);
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<ServiceBackendPort> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.Name);
    n += 1 + l + sovGenerated((uint64)l);
    n += 1 + sovGenerated((uint64)m.Number);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<ServiceCIDR> Ꮡm) {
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

internal static nint /*n*/ Size⁔(/*this*/ ж<ServiceCIDRList> Ꮡm) {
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
            ref var e = ref heap(new ServiceCIDR(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<ServiceCIDRSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.CIDRs) > 0) {
        foreach (var (_, s) in range(m.CIDRs)) {
            l = len(s);
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<ServiceCIDRStatus> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.Conditions) > 0) {
        foreach (var (_, vᴛ1) in range(m.Conditions)) {
            ref var e = ref heap(new v1.Condition(), out var Ꮡe);
            e = vᴛ1;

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
internal static @string String⁔(/*this*/ ж<HTTPIngressPath> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&HTTPIngressPath{",
        @"Path:"u8 + fmt.Sprintf("%v"u8, @this.Path) + @","u8,
        @"Backend:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑBackend.String(), "IngressBackend", "IngressBackend", 1), @"&", @"", 1) + @","u8,
        @"PathType:"u8 + valueToStringGenerated(@this.PathType.OrTypedNil()) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<HTTPIngressRuleValue> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForPaths = "[]HTTPIngressPath{";
    foreach (var (_, vᴛ1) in range(@this.Paths)) {
        ref var f = ref heap(new HTTPIngressPath(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForPaths += strings.Replace(strings.Replace(Ꮡf.String(), "HTTPIngressPath", "HTTPIngressPath", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForPaths += "}"u8;
    @string s = strings.Join([@"&HTTPIngressRuleValue{",
        @"Paths:"u8 + repeatedStringForPaths + @","u8,
        @"}"
    ], "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IPAddress> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IPAddress{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "IPAddressSpec", "IPAddressSpec", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IPAddressList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]IPAddress{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new IPAddress(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "IPAddress", "IPAddress", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&IPAddressList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IPAddressSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IPAddressSpec{",
        @"ParentRef:"u8 + strings.Replace(@this.ParentRef.String(), "ParentReference", "ParentReference", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IPBlock> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IPBlock{",
        @"CIDR:"u8 + fmt.Sprintf("%v"u8, @this.CIDR) + @","u8,
        @"Except:"u8 + fmt.Sprintf("%v"u8, @this.Except) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<Ingress> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&Ingress{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "IngressSpec", "IngressSpec", 1), @"&", @"", 1) + @","u8,
        @"Status:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑStatus.String(), "IngressStatus", "IngressStatus", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressBackend> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressBackend{",
        @"Resource:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.Resource.OrTypedNil()), "TypedLocalObjectReference", "v11.TypedLocalObjectReference", 1) + @","u8,
        @"Service:"u8 + strings.Replace(@this.Service.String(), "IngressServiceBackend", "IngressServiceBackend", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressClass> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressClass{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "IngressClassSpec", "IngressClassSpec", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressClassList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]IngressClass{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new IngressClass(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "IngressClass", "IngressClass", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&IngressClassList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressClassParametersReference> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressClassParametersReference{",
        @"APIGroup:"u8 + valueToStringGenerated(@this.APIGroup.OrTypedNil()) + @","u8,
        @"Kind:"u8 + fmt.Sprintf("%v"u8, @this.Kind) + @","u8,
        @"Name:"u8 + fmt.Sprintf("%v"u8, @this.Name) + @","u8,
        @"Scope:"u8 + valueToStringGenerated(@this.Scope.OrTypedNil()) + @","u8,
        @"Namespace:"u8 + valueToStringGenerated(@this.Namespace.OrTypedNil()) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressClassSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressClassSpec{",
        @"Controller:"u8 + fmt.Sprintf("%v"u8, @this.Controller) + @","u8,
        @"Parameters:"u8 + strings.Replace(@this.Parameters.String(), "IngressClassParametersReference", "IngressClassParametersReference", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]Ingress{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new Ingress(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "Ingress", "Ingress", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&IngressList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressLoadBalancerIngress> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForPorts = "[]IngressPortStatus{";
    foreach (var (_, vᴛ1) in range(@this.Ports)) {
        ref var f = ref heap(new IngressPortStatus(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForPorts += strings.Replace(strings.Replace(Ꮡf.String(), "IngressPortStatus", "IngressPortStatus", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForPorts += "}"u8;
    @string s = strings.Join(slice<@string>([@"&IngressLoadBalancerIngress{",
        @"IP:"u8 + fmt.Sprintf("%v"u8, @this.IP) + @","u8,
        @"Hostname:"u8 + fmt.Sprintf("%v"u8, @this.Hostname) + @","u8,
        @"Ports:"u8 + repeatedStringForPorts + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressLoadBalancerStatus> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForIngress = "[]IngressLoadBalancerIngress{";
    foreach (var (_, vᴛ1) in range(@this.Ingress)) {
        ref var f = ref heap(new IngressLoadBalancerIngress(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForIngress += strings.Replace(strings.Replace(Ꮡf.String(), "IngressLoadBalancerIngress", "IngressLoadBalancerIngress", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForIngress += "}"u8;
    @string s = strings.Join([@"&IngressLoadBalancerStatus{",
        @"Ingress:"u8 + repeatedStringForIngress + @","u8,
        @"}"
    ], "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressPortStatus> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressPortStatus{",
        @"Port:"u8 + fmt.Sprintf("%v"u8, @this.Port) + @","u8,
        @"Protocol:"u8 + fmt.Sprintf("%v"u8, @this.Protocol) + @","u8,
        @"Error:"u8 + valueToStringGenerated(@this.Error.OrTypedNil()) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressRule> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressRule{",
        @"Host:"u8 + fmt.Sprintf("%v"u8, @this.Host) + @","u8,
        @"IngressRuleValue:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑIngressRuleValue.String(), "IngressRuleValue", "IngressRuleValue", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressRuleValue> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressRuleValue{",
        @"HTTP:"u8 + strings.Replace(@this.HTTP.String(), "HTTPIngressRuleValue", "HTTPIngressRuleValue", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressServiceBackend> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressServiceBackend{",
        @"Name:"u8 + fmt.Sprintf("%v"u8, @this.Name) + @","u8,
        @"Port:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑPort.String(), "ServiceBackendPort", "ServiceBackendPort", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForTLS = "[]IngressTLS{";
    foreach (var (_, vᴛ1) in range(@this.TLS)) {
        ref var f = ref heap(new IngressTLS(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForTLS += strings.Replace(strings.Replace(Ꮡf.String(), "IngressTLS", "IngressTLS", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForTLS += "}"u8;
    @string repeatedStringForRules = "[]IngressRule{";
    foreach (var (_, vᴛ2) in range(@this.Rules)) {
        ref var f = ref heap(new IngressRule(), out var Ꮡf);
        f = vᴛ2;

        repeatedStringForRules += strings.Replace(strings.Replace(Ꮡf.String(), "IngressRule", "IngressRule", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForRules += "}"u8;
    @string s = strings.Join(slice<@string>([@"&IngressSpec{",
        @"DefaultBackend:"u8 + strings.Replace(@this.DefaultBackend.String(), "IngressBackend", "IngressBackend", 1) + @","u8,
        @"TLS:"u8 + repeatedStringForTLS + @","u8,
        @"Rules:"u8 + repeatedStringForRules + @","u8,
        @"IngressClassName:"u8 + valueToStringGenerated(@this.IngressClassName.OrTypedNil()) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressStatus> Ꮡthis) {
    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressStatus{",
        @"LoadBalancer:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑLoadBalancer.String(), "IngressLoadBalancerStatus", "IngressLoadBalancerStatus", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<IngressTLS> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&IngressTLS{",
        @"Hosts:"u8 + fmt.Sprintf("%v"u8, @this.Hosts) + @","u8,
        @"SecretName:"u8 + fmt.Sprintf("%v"u8, @this.SecretName) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<NetworkPolicy> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&NetworkPolicy{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "NetworkPolicySpec", "NetworkPolicySpec", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<NetworkPolicyEgressRule> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForPorts = "[]NetworkPolicyPort{";
    foreach (var (_, vᴛ1) in range(@this.Ports)) {
        ref var f = ref heap(new NetworkPolicyPort(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForPorts += strings.Replace(strings.Replace(Ꮡf.String(), "NetworkPolicyPort", "NetworkPolicyPort", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForPorts += "}"u8;
    @string repeatedStringForTo = "[]NetworkPolicyPeer{";
    foreach (var (_, vᴛ2) in range(@this.To)) {
        ref var f = ref heap(new NetworkPolicyPeer(), out var Ꮡf);
        f = vᴛ2;

        repeatedStringForTo += strings.Replace(strings.Replace(Ꮡf.String(), "NetworkPolicyPeer", "NetworkPolicyPeer", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForTo += "}"u8;
    @string s = strings.Join([@"&NetworkPolicyEgressRule{",
        @"Ports:"u8 + repeatedStringForPorts + @","u8,
        @"To:"u8 + repeatedStringForTo + @","u8,
        @"}"
    ], "");
    return s;
}
internal static @string String⁔(/*this*/ ж<NetworkPolicyIngressRule> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForPorts = "[]NetworkPolicyPort{";
    foreach (var (_, vᴛ1) in range(@this.Ports)) {
        ref var f = ref heap(new NetworkPolicyPort(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForPorts += strings.Replace(strings.Replace(Ꮡf.String(), "NetworkPolicyPort", "NetworkPolicyPort", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForPorts += "}"u8;
    @string repeatedStringForFrom = "[]NetworkPolicyPeer{";
    foreach (var (_, vᴛ2) in range(@this.From)) {
        ref var f = ref heap(new NetworkPolicyPeer(), out var Ꮡf);
        f = vᴛ2;

        repeatedStringForFrom += strings.Replace(strings.Replace(Ꮡf.String(), "NetworkPolicyPeer", "NetworkPolicyPeer", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForFrom += "}"u8;
    @string s = strings.Join([@"&NetworkPolicyIngressRule{",
        @"Ports:"u8 + repeatedStringForPorts + @","u8,
        @"From:"u8 + repeatedStringForFrom + @","u8,
        @"}"
    ], "");
    return s;
}
internal static @string String⁔(/*this*/ ж<NetworkPolicyList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]NetworkPolicy{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new NetworkPolicy(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "NetworkPolicy", "NetworkPolicy", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&NetworkPolicyList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<NetworkPolicyPeer> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&NetworkPolicyPeer{",
        @"PodSelector:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.PodSelector.OrTypedNil()), "LabelSelector", "v1.LabelSelector", 1) + @","u8,
        @"NamespaceSelector:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.NamespaceSelector.OrTypedNil()), "LabelSelector", "v1.LabelSelector", 1) + @","u8,
        @"IPBlock:"u8 + strings.Replace(@this.IPBlock.String(), "IPBlock", "IPBlock", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<NetworkPolicyPort> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&NetworkPolicyPort{",
        @"Protocol:"u8 + valueToStringGenerated(@this.Protocol.OrTypedNil()) + @","u8,
        @"Port:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.Port.OrTypedNil()), "IntOrString", "intstr.IntOrString", 1) + @","u8,
        @"EndPort:"u8 + valueToStringGenerated(@this.EndPort.OrTypedNil()) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<NetworkPolicySpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForIngress = "[]NetworkPolicyIngressRule{";
    foreach (var (_, vᴛ1) in range(@this.Ingress)) {
        ref var f = ref heap(new NetworkPolicyIngressRule(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForIngress += strings.Replace(strings.Replace(Ꮡf.String(), "NetworkPolicyIngressRule", "NetworkPolicyIngressRule", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForIngress += "}"u8;
    @string repeatedStringForEgress = "[]NetworkPolicyEgressRule{";
    foreach (var (_, vᴛ2) in range(@this.Egress)) {
        ref var f = ref heap(new NetworkPolicyEgressRule(), out var Ꮡf);
        f = vᴛ2;

        repeatedStringForEgress += strings.Replace(strings.Replace(Ꮡf.String(), "NetworkPolicyEgressRule", "NetworkPolicyEgressRule", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForEgress += "}"u8;
    @string s = strings.Join(slice<@string>([@"&NetworkPolicySpec{",
        @"PodSelector:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.PodSelector), "LabelSelector", "v1.LabelSelector", 1), @"&", @"", 1) + @","u8,
        @"Ingress:"u8 + repeatedStringForIngress + @","u8,
        @"Egress:"u8 + repeatedStringForEgress + @","u8,
        @"PolicyTypes:"u8 + fmt.Sprintf("%v"u8, @this.PolicyTypes) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<ParentReference> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&ParentReference{",
        @"Group:"u8 + fmt.Sprintf("%v"u8, @this.Group) + @","u8,
        @"Resource:"u8 + fmt.Sprintf("%v"u8, @this.Resource) + @","u8,
        @"Namespace:"u8 + fmt.Sprintf("%v"u8, @this.Namespace) + @","u8,
        @"Name:"u8 + fmt.Sprintf("%v"u8, @this.Name) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<ServiceBackendPort> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&ServiceBackendPort{",
        @"Name:"u8 + fmt.Sprintf("%v"u8, @this.Name) + @","u8,
        @"Number:"u8 + fmt.Sprintf("%v"u8, @this.Number) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<ServiceCIDR> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&ServiceCIDR{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "ServiceCIDRSpec", "ServiceCIDRSpec", 1), @"&", @"", 1) + @","u8,
        @"Status:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑStatus.String(), "ServiceCIDRStatus", "ServiceCIDRStatus", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<ServiceCIDRList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]ServiceCIDR{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new ServiceCIDR(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "ServiceCIDR", "ServiceCIDR", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&ServiceCIDRList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<ServiceCIDRSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&ServiceCIDRSpec{",
        @"CIDRs:"u8 + fmt.Sprintf("%v"u8, @this.CIDRs) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<ServiceCIDRStatus> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForConditions = "[]Condition{";
    foreach (var (_, f) in range(@this.Conditions)) {
        repeatedStringForConditions += fmt.Sprintf("%v"u8, f) + ","u8;
    }
    repeatedStringForConditions += "}"u8;
    @string s = strings.Join([@"&ServiceCIDRStatus{",
        @"Conditions:"u8 + repeatedStringForConditions + @","u8,
        @"}"
    ], "");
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
internal static error Unmarshal⁔(/*this*/ ref HTTPIngressPath m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: HTTPIngressPath: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: HTTPIngressPath: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Path"u8, wireType);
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
            m.Path = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Backend"u8, wireType);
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
                var err = m.Backend.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field PathType"u8, wireType);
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
            ref var s = ref heap<PathType>((PathType)(dAtA.slice(iNdEx, postIndex)), out var Ꮡs);
            m.PathType = Ꮡs;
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
internal static error Unmarshal⁔(/*this*/ ref HTTPIngressRuleValue m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: HTTPIngressRuleValue: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: HTTPIngressRuleValue: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Paths"u8, wireType);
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
            m.Paths = append(m.Paths, new HTTPIngressPath());
            {
                var err = m.Paths[len(m.Paths) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IPAddress m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IPAddress: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IPAddress: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref IPAddressList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IPAddressList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IPAddressList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new IPAddress());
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
internal static error Unmarshal⁔(/*this*/ ref IPAddressSpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IPAddressSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IPAddressSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field ParentRef"u8, wireType);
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
            if (m.ParentRef == nil) {
                m.ParentRef = Ꮡ(new ParentReference());
            }
            {
                var err = m.ParentRef.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IPBlock m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IPBlock: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IPBlock: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field CIDR"u8, wireType);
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
            m.CIDR = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Except"u8, wireType);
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
            m.Except = append(m.Except, (@string)(dAtA.slice(iNdEx, postIndex)));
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
internal static error Unmarshal⁔(/*this*/ ref Ingress m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: Ingress: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: Ingress: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref IngressBackend m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressBackend: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressBackend: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Resource"u8, wireType);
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
            if (m.Resource == nil) {
                m.Resource = Ꮡ(new v11.TypedLocalObjectReference());
            }
            {
                var err = m.Resource.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Service"u8, wireType);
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
            if (m.Service == nil) {
                m.Service = Ꮡ(new IngressServiceBackend());
            }
            {
                var err = m.Service.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IngressClass m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressClass: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressClass: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref IngressClassList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressClassList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressClassList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new IngressClass());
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
internal static error Unmarshal⁔(/*this*/ ref IngressClassParametersReference m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressClassParametersReference: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressClassParametersReference: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field APIGroup"u8, wireType);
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
            m.APIGroup = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Kind"u8, wireType);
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
            m.Kind = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 3: {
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
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Scope"u8, wireType);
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
            m.Scope = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 5: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Namespace"u8, wireType);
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
            m.Namespace = Ꮡs;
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
internal static error Unmarshal⁔(/*this*/ ref IngressClassSpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressClassSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressClassSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Controller"u8, wireType);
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
            m.Controller = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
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
                m.Parameters = Ꮡ(new IngressClassParametersReference());
            }
            {
                var err = m.Parameters.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IngressList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new Ingress());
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
internal static error Unmarshal⁔(/*this*/ ref IngressLoadBalancerIngress m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressLoadBalancerIngress: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressLoadBalancerIngress: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field IP"u8, wireType);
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
            m.IP = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Hostname"u8, wireType);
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
            m.Hostname = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Ports"u8, wireType);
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
            m.Ports = append(m.Ports, new IngressPortStatus());
            {
                var err = m.Ports[len(m.Ports) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IngressLoadBalancerStatus m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressLoadBalancerStatus: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressLoadBalancerStatus: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Ingress"u8, wireType);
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
            m.Ingress = append(m.Ingress, new IngressLoadBalancerIngress());
            {
                var err = m.Ingress[len(m.Ingress) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IngressPortStatus m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressPortStatus: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressPortStatus: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field Port"u8, wireType);
            }
            m.Port = 0;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                m.Port |= (int32)(((int32)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Protocol"u8, wireType);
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
            m.Protocol = (v11.Protocol)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Error"u8, wireType);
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
            m.Error = Ꮡs;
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
internal static error Unmarshal⁔(/*this*/ ref IngressRule m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressRule: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressRule: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Host"u8, wireType);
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
            m.Host = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field IngressRuleValue"u8, wireType);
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
                var err = m.IngressRuleValue.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IngressRuleValue m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressRuleValue: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressRuleValue: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field HTTP"u8, wireType);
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
            if (m.HTTP == nil) {
                m.HTTP = Ꮡ(new HTTPIngressRuleValue());
            }
            {
                var err = m.HTTP.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IngressServiceBackend m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressServiceBackend: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressServiceBackend: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
                return fmt.Errorf("proto: wrong wireType = %d for field Port"u8, wireType);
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
                var err = m.Port.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IngressSpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field DefaultBackend"u8, wireType);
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
            if (m.DefaultBackend == nil) {
                m.DefaultBackend = Ꮡ(new IngressBackend());
            }
            {
                var err = m.DefaultBackend.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field TLS"u8, wireType);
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
            m.TLS = append(m.TLS, new IngressTLS());
            {
                var err = m.TLS[len(m.TLS) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Rules"u8, wireType);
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
            m.Rules = append(m.Rules, new IngressRule());
            {
                var err = m.Rules[len(m.Rules) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field IngressClassName"u8, wireType);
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
            m.IngressClassName = Ꮡs;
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
internal static error Unmarshal⁔(/*this*/ ref IngressStatus m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressStatus: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressStatus: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field LoadBalancer"u8, wireType);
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
                var err = m.LoadBalancer.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref IngressTLS m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: IngressTLS: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: IngressTLS: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Hosts"u8, wireType);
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
            m.Hosts = append(m.Hosts, (@string)(dAtA.slice(iNdEx, postIndex)));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field SecretName"u8, wireType);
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
            m.SecretName = (@string)(dAtA.slice(iNdEx, postIndex));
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
internal static error Unmarshal⁔(/*this*/ ref NetworkPolicy m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: NetworkPolicy: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: NetworkPolicy: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref NetworkPolicyEgressRule m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: NetworkPolicyEgressRule: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: NetworkPolicyEgressRule: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Ports"u8, wireType);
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
            m.Ports = append(m.Ports, new NetworkPolicyPort());
            {
                var err = m.Ports[len(m.Ports) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field To"u8, wireType);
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
            m.To = append(m.To, new NetworkPolicyPeer());
            {
                var err = m.To[len(m.To) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref NetworkPolicyIngressRule m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: NetworkPolicyIngressRule: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: NetworkPolicyIngressRule: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Ports"u8, wireType);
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
            m.Ports = append(m.Ports, new NetworkPolicyPort());
            {
                var err = m.Ports[len(m.Ports) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field From"u8, wireType);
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
            m.From = append(m.From, new NetworkPolicyPeer());
            {
                var err = m.From[len(m.From) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref NetworkPolicyList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: NetworkPolicyList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: NetworkPolicyList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new NetworkPolicy());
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
internal static error Unmarshal⁔(/*this*/ ref NetworkPolicyPeer m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: NetworkPolicyPeer: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: NetworkPolicyPeer: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field PodSelector"u8, wireType);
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
            if (m.PodSelector == nil) {
                m.PodSelector = Ꮡ(new v1.LabelSelector());
            }
            {
                var err = m.PodSelector.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field NamespaceSelector"u8, wireType);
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
            if (m.NamespaceSelector == nil) {
                m.NamespaceSelector = Ꮡ(new v1.LabelSelector());
            }
            {
                var err = m.NamespaceSelector.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field IPBlock"u8, wireType);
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
            if (m.IPBlock == nil) {
                m.IPBlock = Ꮡ(new IPBlock());
            }
            {
                var err = m.IPBlock.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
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
internal static error Unmarshal⁔(/*this*/ ref NetworkPolicyPort m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: NetworkPolicyPort: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: NetworkPolicyPort: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Protocol"u8, wireType);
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
            ref var s = ref heap<v11.Protocol>((v11.Protocol)(dAtA.slice(iNdEx, postIndex)), out var Ꮡs);
            m.Protocol = Ꮡs;
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Port"u8, wireType);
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
            if (m.Port == nil) {
                m.Port = Ꮡ(new intstr.IntOrString());
            }
            {
                var err = m.Port.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field EndPort"u8, wireType);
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
            m.EndPort = Ꮡv;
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
internal static error Unmarshal⁔(/*this*/ ref NetworkPolicySpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: NetworkPolicySpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: NetworkPolicySpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field PodSelector"u8, wireType);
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
                var err = m.PodSelector.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Ingress"u8, wireType);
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
            m.Ingress = append(m.Ingress, new NetworkPolicyIngressRule());
            {
                var err = m.Ingress[len(m.Ingress) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Egress"u8, wireType);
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
            m.Egress = append(m.Egress, new NetworkPolicyEgressRule());
            {
                var err = m.Egress[len(m.Egress) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field PolicyTypes"u8, wireType);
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
            m.PolicyTypes = append(m.PolicyTypes, (PolicyType)(dAtA.slice(iNdEx, postIndex)));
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
internal static error Unmarshal⁔(/*this*/ ref ParentReference m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: ParentReference: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: ParentReference: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Group"u8, wireType);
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
            m.Group = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Resource"u8, wireType);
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
            m.Resource = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Namespace"u8, wireType);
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
            m.Namespace = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 4: {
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
internal static error Unmarshal⁔(/*this*/ ref ServiceBackendPort m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: ServiceBackendPort: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: ServiceBackendPort: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            if (wireType != 0) {
                return fmt.Errorf("proto: wrong wireType = %d for field Number"u8, wireType);
            }
            m.Number = 0;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                m.Number |= (int32)(((int32)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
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
internal static error Unmarshal⁔(/*this*/ ref ServiceCIDR m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: ServiceCIDR: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: ServiceCIDR: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref ServiceCIDRList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: ServiceCIDRList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: ServiceCIDRList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new ServiceCIDR());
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
internal static error Unmarshal⁔(/*this*/ ref ServiceCIDRSpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: ServiceCIDRSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: ServiceCIDRSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field CIDRs"u8, wireType);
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
            m.CIDRs = append(m.CIDRs, (@string)(dAtA.slice(iNdEx, postIndex)));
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
internal static error Unmarshal⁔(/*this*/ ref ServiceCIDRStatus m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: ServiceCIDRStatus: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: ServiceCIDRStatus: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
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
            m.Conditions = append(m.Conditions, new v1.Condition());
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

} // end v1_package
