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

using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<HTTPIngressPath> Ꮡin, ж<HTTPIngressPath> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PathType != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPathType, Ꮡout.ᏑPathType);
        outΔ1.ValueSlot = @new<PathType>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    Ꮡin.ᏑBackend.DeepCopyInto(Ꮡout.ᏑBackend);
    return;
}

internal static ж<HTTPIngressPath> DeepCopy⁔(/*this*/ ж<HTTPIngressPath> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HTTPIngressPath>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HTTPIngressRuleValue> Ꮡin, ж<HTTPIngressRuleValue> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Paths != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPaths, Ꮡout.ᏑPaths);
        outΔ1.ValueSlot = new slice<HTTPIngressPath>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<HTTPIngressRuleValue> DeepCopy⁔(/*this*/ ж<HTTPIngressRuleValue> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HTTPIngressRuleValue>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IPAddress> Ꮡin, ж<IPAddress> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<IPAddress> DeepCopy⁔(/*this*/ ж<IPAddress> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IPAddress>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<IPAddress> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new IPAddressжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IPAddressList> Ꮡin, ж<IPAddressList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<IPAddress>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IPAddressList> DeepCopy⁔(/*this*/ ж<IPAddressList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IPAddressList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<IPAddressList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new IPAddressListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IPAddressSpec> Ꮡin, ж<IPAddressSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ParentRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParentRef, Ꮡout.ᏑParentRef);
        outΔ1.ValueSlot = @new<ParentReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<IPAddressSpec> DeepCopy⁔(/*this*/ ж<IPAddressSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IPAddressSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IPBlock> Ꮡin, ж<IPBlock> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Except != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExcept, Ꮡout.ᏑExcept);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<IPBlock> DeepCopy⁔(/*this*/ ж<IPBlock> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IPBlock>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Ingress> Ꮡin, ж<Ingress> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Ingress> DeepCopy⁔(/*this*/ ж<Ingress> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Ingress>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Ingress> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new IngressжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressBackend> Ꮡin, ж<IngressBackend> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Service != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑService, Ꮡout.ᏑService);
        outΔ1.ValueSlot = @new<IngressServiceBackend>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Resource != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResource, Ꮡout.ᏑResource);
        outΔ2.ValueSlot = @new<corev1.TypedLocalObjectReference>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<IngressBackend> DeepCopy⁔(/*this*/ ж<IngressBackend> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressBackend>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressClass> Ꮡin, ж<IngressClass> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<IngressClass> DeepCopy⁔(/*this*/ ж<IngressClass> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressClass>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<IngressClass> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new IngressClassжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressClassList> Ꮡin, ж<IngressClassList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<IngressClass>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressClassList> DeepCopy⁔(/*this*/ ж<IngressClassList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressClassList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<IngressClassList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new IngressClassListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressClassParametersReference> Ꮡin, ж<IngressClassParametersReference> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.APIGroup != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAPIGroup, Ꮡout.ᏑAPIGroup);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Scope != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑScope, Ꮡout.ᏑScope);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Namespace != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑNamespace, Ꮡout.ᏑNamespace);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<IngressClassParametersReference> DeepCopy⁔(/*this*/ ж<IngressClassParametersReference> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressClassParametersReference>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressClassSpec> Ꮡin, ж<IngressClassSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Parameters != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParameters, Ꮡout.ᏑParameters);
        outΔ1.ValueSlot = @new<IngressClassParametersReference>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<IngressClassSpec> DeepCopy⁔(/*this*/ ж<IngressClassSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressClassSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressList> Ꮡin, ж<IngressList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Ingress>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressList> DeepCopy⁔(/*this*/ ж<IngressList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<IngressList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new IngressListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressLoadBalancerIngress> Ꮡin, ж<IngressLoadBalancerIngress> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ports != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ1.ValueSlot = new slice<IngressPortStatus>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressLoadBalancerIngress> DeepCopy⁔(/*this*/ ж<IngressLoadBalancerIngress> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressLoadBalancerIngress>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressLoadBalancerStatus> Ꮡin, ж<IngressLoadBalancerStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ingress != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIngress, Ꮡout.ᏑIngress);
        outΔ1.ValueSlot = new slice<IngressLoadBalancerIngress>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressLoadBalancerStatus> DeepCopy⁔(/*this*/ ж<IngressLoadBalancerStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressLoadBalancerStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressPortStatus> Ꮡin, ж<IngressPortStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Error != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑError, Ꮡout.ᏑError);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<IngressPortStatus> DeepCopy⁔(/*this*/ ж<IngressPortStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressPortStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressRule> Ꮡin, ж<IngressRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑIngressRuleValue.DeepCopyInto(Ꮡout.ᏑIngressRuleValue);
    return;
}

internal static ж<IngressRule> DeepCopy⁔(/*this*/ ж<IngressRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressRuleValue> Ꮡin, ж<IngressRuleValue> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.HTTP != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHTTP, Ꮡout.ᏑHTTP);
        outΔ1.ValueSlot = @new<HTTPIngressRuleValue>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<IngressRuleValue> DeepCopy⁔(/*this*/ ж<IngressRuleValue> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressRuleValue>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref IngressServiceBackend @in, ж<IngressServiceBackend> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Port = @in.Port;
    return;
}

internal static ж<IngressServiceBackend> DeepCopy⁔(/*this*/ ж<IngressServiceBackend> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressServiceBackend>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressSpec> Ꮡin, ж<IngressSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.IngressClassName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIngressClassName, Ꮡout.ᏑIngressClassName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.DefaultBackend != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDefaultBackend, Ꮡout.ᏑDefaultBackend);
        outΔ2.ValueSlot = @new<IngressBackend>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.TLS != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTLS, Ꮡout.ᏑTLS);
        outΔ3.ValueSlot = new slice<IngressTLS>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.Rules != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ4.ValueSlot = new slice<IngressRule>(len(inΔ4.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressSpec> DeepCopy⁔(/*this*/ ж<IngressSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressStatus> Ꮡin, ж<IngressStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑLoadBalancer.DeepCopyInto(Ꮡout.ᏑLoadBalancer);
    return;
}

internal static ж<IngressStatus> DeepCopy⁔(/*this*/ ж<IngressStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressTLS> Ꮡin, ж<IngressTLS> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Hosts != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHosts, Ꮡout.ᏑHosts);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<IngressTLS> DeepCopy⁔(/*this*/ ж<IngressTLS> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressTLS>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicy> Ꮡin, ж<NetworkPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<NetworkPolicy> DeepCopy⁔(/*this*/ ж<NetworkPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<NetworkPolicy> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NetworkPolicyжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyEgressRule> Ꮡin, ж<NetworkPolicyEgressRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ports != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ1.ValueSlot = new slice<NetworkPolicyPort>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.To != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTo, Ꮡout.ᏑTo);
        outΔ2.ValueSlot = new slice<NetworkPolicyPeer>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NetworkPolicyEgressRule> DeepCopy⁔(/*this*/ ж<NetworkPolicyEgressRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyEgressRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyIngressRule> Ꮡin, ж<NetworkPolicyIngressRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ports != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ1.ValueSlot = new slice<NetworkPolicyPort>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.From != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFrom, Ꮡout.ᏑFrom);
        outΔ2.ValueSlot = new slice<NetworkPolicyPeer>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NetworkPolicyIngressRule> DeepCopy⁔(/*this*/ ж<NetworkPolicyIngressRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyIngressRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyList> Ꮡin, ж<NetworkPolicyList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<NetworkPolicy>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NetworkPolicyList> DeepCopy⁔(/*this*/ ж<NetworkPolicyList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<NetworkPolicyList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NetworkPolicyListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyPeer> Ꮡin, ж<NetworkPolicyPeer> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PodSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPodSelector, Ꮡout.ᏑPodSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.NamespaceSelector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNamespaceSelector, Ꮡout.ᏑNamespaceSelector);
        outΔ2.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.IPBlock != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑIPBlock, Ꮡout.ᏑIPBlock);
        outΔ3.ValueSlot = @new<IPBlock>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<NetworkPolicyPeer> DeepCopy⁔(/*this*/ ж<NetworkPolicyPeer> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyPeer>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyPort> Ꮡin, ж<NetworkPolicyPort> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Protocol != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑProtocol, Ꮡout.ᏑProtocol);
        outΔ1.ValueSlot = @new<corev1.Protocol>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Port != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPort, Ꮡout.ᏑPort);
        outΔ2.ValueSlot = @new<intstr.IntOrString>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.EndPort != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑEndPort, Ꮡout.ᏑEndPort);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<NetworkPolicyPort> DeepCopy⁔(/*this*/ ж<NetworkPolicyPort> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyPort>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicySpec> Ꮡin, ж<NetworkPolicySpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑPodSelector.DeepCopyInto(Ꮡout.ᏑPodSelector);
    if (@in.Ingress != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIngress, Ꮡout.ᏑIngress);
        outΔ1.ValueSlot = new slice<NetworkPolicyIngressRule>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Egress != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑEgress, Ꮡout.ᏑEgress);
        outΔ2.ValueSlot = new slice<NetworkPolicyEgressRule>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.PolicyTypes != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPolicyTypes, Ꮡout.ᏑPolicyTypes);
        outΔ3.ValueSlot = new slice<PolicyType>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<NetworkPolicySpec> DeepCopy⁔(/*this*/ ж<NetworkPolicySpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicySpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ParentReference @in, ж<ParentReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ParentReference> DeepCopy⁔(/*this*/ ж<ParentReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ParentReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ServiceBackendPort @in, ж<ServiceBackendPort> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ServiceBackendPort> DeepCopy⁔(/*this*/ ж<ServiceBackendPort> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceBackendPort>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceCIDR> Ꮡin, ж<ServiceCIDR> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<ServiceCIDR> DeepCopy⁔(/*this*/ ж<ServiceCIDR> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceCIDR>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ServiceCIDR> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ServiceCIDRжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceCIDRList> Ꮡin, ж<ServiceCIDRList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ServiceCIDR>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ServiceCIDRList> DeepCopy⁔(/*this*/ ж<ServiceCIDRList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceCIDRList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ServiceCIDRList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ServiceCIDRListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceCIDRSpec> Ꮡin, ж<ServiceCIDRSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CIDRs != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCIDRs, Ꮡout.ᏑCIDRs);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<ServiceCIDRSpec> DeepCopy⁔(/*this*/ ж<ServiceCIDRSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceCIDRSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceCIDRStatus> Ꮡin, ж<ServiceCIDRStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<metav1.Condition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ServiceCIDRStatus> DeepCopy⁔(/*this*/ ж<ServiceCIDRStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceCIDRStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
