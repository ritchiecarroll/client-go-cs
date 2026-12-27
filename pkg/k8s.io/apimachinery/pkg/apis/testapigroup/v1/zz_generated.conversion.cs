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

namespace go.k8s.io.apimachinery.pkg.apis.testapigroup;

using @unsafe = unsafe_package;
using testapigroup = global::go.k8s.io.apimachinery.pkg.apis.testapigroup_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

internal static void initΔ1() {
    localSchemeBuilder.Register(RegisterConversions);
}

public static error RegisterConversions(ж<runtime.Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddGeneratedConversionFunc((ж<Carp>)nil, (ж<testapigroup.Carp>)nil, [GoFunc("RegisterConversions.func1")] (any a, any b, conversion.Scope scope) => Convert_v1_Carp_To_testapigroup_Carp(a._<ж<Carp>>(), b._<ж<testapigroup.Carp>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<testapigroup.Carp>)nil, (ж<Carp>)nil, [GoFunc("RegisterConversions.func2")] (any a, any b, conversion.Scope scope) => Convert_testapigroup_Carp_To_v1_Carp(a._<ж<testapigroup.Carp>>(), b._<ж<Carp>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<CarpCondition>)nil, (ж<testapigroup.CarpCondition>)nil, [GoFunc("RegisterConversions.func3")] (any a, any b, conversion.Scope scope) => Convert_v1_CarpCondition_To_testapigroup_CarpCondition(a._<ж<CarpCondition>>(), b._<ж<testapigroup.CarpCondition>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<testapigroup.CarpCondition>)nil, (ж<CarpCondition>)nil, [GoFunc("RegisterConversions.func4")] (any a, any b, conversion.Scope scope) => Convert_testapigroup_CarpCondition_To_v1_CarpCondition(a._<ж<testapigroup.CarpCondition>>(), b._<ж<CarpCondition>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<CarpInfo>)nil, (ж<testapigroup.CarpInfo>)nil, [GoFunc("RegisterConversions.func5")] (any a, any b, conversion.Scope scope) => Convert_v1_CarpInfo_To_testapigroup_CarpInfo(a._<ж<CarpInfo>>(), b._<ж<testapigroup.CarpInfo>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<testapigroup.CarpInfo>)nil, (ж<CarpInfo>)nil, [GoFunc("RegisterConversions.func6")] (any a, any b, conversion.Scope scope) => Convert_testapigroup_CarpInfo_To_v1_CarpInfo(a._<ж<testapigroup.CarpInfo>>(), b._<ж<CarpInfo>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<CarpList>)nil, (ж<testapigroup.CarpList>)nil, [GoFunc("RegisterConversions.func7")] (any a, any b, conversion.Scope scope) => Convert_v1_CarpList_To_testapigroup_CarpList(a._<ж<CarpList>>(), b._<ж<testapigroup.CarpList>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<testapigroup.CarpList>)nil, (ж<CarpList>)nil, [GoFunc("RegisterConversions.func8")] (any a, any b, conversion.Scope scope) => Convert_testapigroup_CarpList_To_v1_CarpList(a._<ж<testapigroup.CarpList>>(), b._<ж<CarpList>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<CarpSpec>)nil, (ж<testapigroup.CarpSpec>)nil, [GoFunc("RegisterConversions.func9")] (any a, any b, conversion.Scope scope) => Convert_v1_CarpSpec_To_testapigroup_CarpSpec(a._<ж<CarpSpec>>(), b._<ж<testapigroup.CarpSpec>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<testapigroup.CarpSpec>)nil, (ж<CarpSpec>)nil, [GoFunc("RegisterConversions.func10")] (any a, any b, conversion.Scope scope) => Convert_testapigroup_CarpSpec_To_v1_CarpSpec(a._<ж<testapigroup.CarpSpec>>(), b._<ж<CarpSpec>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<CarpStatus>)nil, (ж<testapigroup.CarpStatus>)nil, [GoFunc("RegisterConversions.func11")] (any a, any b, conversion.Scope scope) => Convert_v1_CarpStatus_To_testapigroup_CarpStatus(a._<ж<CarpStatus>>(), b._<ж<testapigroup.CarpStatus>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<testapigroup.CarpStatus>)nil, (ж<CarpStatus>)nil, [GoFunc("RegisterConversions.func12")] (any a, any b, conversion.Scope scope) => Convert_testapigroup_CarpStatus_To_v1_CarpStatus(a._<ж<testapigroup.CarpStatus>>(), b._<ж<CarpStatus>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error autoConvert_v1_Carp_To_testapigroup_Carp(ж<Carp> Ꮡin, ж<testapigroup.Carp> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ObjectMeta = @in.ObjectMeta;
    {
        var err = Convert_v1_CarpSpec_To_testapigroup_CarpSpec(Ꮡin.ᏑSpec, Ꮡout.ᏑSpec, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_v1_CarpStatus_To_testapigroup_CarpStatus(Ꮡin.ᏑStatus, Ꮡout.ᏑStatus, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error Convert_v1_Carp_To_testapigroup_Carp(ж<Carp> @in, ж<testapigroup.Carp> @out, conversion.Scope s) {
    return autoConvert_v1_Carp_To_testapigroup_Carp(@in, @out, s);
}

internal static error autoConvert_testapigroup_Carp_To_v1_Carp(ж<testapigroup.Carp> Ꮡin, ж<Carp> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ObjectMeta = @in.ObjectMeta;
    {
        var err = Convert_testapigroup_CarpSpec_To_v1_CarpSpec(Ꮡin.ᏑSpec, Ꮡout.ᏑSpec, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_testapigroup_CarpStatus_To_v1_CarpStatus(Ꮡin.ᏑStatus, Ꮡout.ᏑStatus, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error Convert_testapigroup_Carp_To_v1_Carp(ж<testapigroup.Carp> @in, ж<Carp> @out, conversion.Scope s) {
    return autoConvert_testapigroup_Carp_To_v1_Carp(@in, @out, s);
}

internal static error autoConvert_v1_CarpCondition_To_testapigroup_CarpCondition(ж<CarpCondition> @in, ref testapigroup.CarpCondition @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<CarpCondition, testapigroup.CarpCondition>();
    return default;
}

public static error Convert_v1_CarpCondition_To_testapigroup_CarpCondition(ж<CarpCondition> @in, ж<testapigroup.CarpCondition> @out, conversion.Scope s) {
    return autoConvert_v1_CarpCondition_To_testapigroup_CarpCondition(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_testapigroup_CarpCondition_To_v1_CarpCondition(ж<testapigroup.CarpCondition> @in, ref CarpCondition @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<testapigroup.CarpCondition, CarpCondition>();
    return default;
}

public static error Convert_testapigroup_CarpCondition_To_v1_CarpCondition(ж<testapigroup.CarpCondition> @in, ж<CarpCondition> @out, conversion.Scope s) {
    return autoConvert_testapigroup_CarpCondition_To_v1_CarpCondition(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_v1_CarpInfo_To_testapigroup_CarpInfo(ж<CarpInfo> @in, ref testapigroup.CarpInfo @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<CarpInfo, testapigroup.CarpInfo>();
    return default;
}

public static error Convert_v1_CarpInfo_To_testapigroup_CarpInfo(ж<CarpInfo> @in, ж<testapigroup.CarpInfo> @out, conversion.Scope s) {
    return autoConvert_v1_CarpInfo_To_testapigroup_CarpInfo(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_testapigroup_CarpInfo_To_v1_CarpInfo(ж<testapigroup.CarpInfo> @in, ref CarpInfo @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<testapigroup.CarpInfo, CarpInfo>();
    return default;
}

public static error Convert_testapigroup_CarpInfo_To_v1_CarpInfo(ж<testapigroup.CarpInfo> @in, ж<CarpInfo> @out, conversion.Scope s) {
    return autoConvert_testapigroup_CarpInfo_To_v1_CarpInfo(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_v1_CarpList_To_testapigroup_CarpList(ж<CarpList> Ꮡin, ж<testapigroup.CarpList> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ListMeta = @in.ListMeta;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<testapigroup.Carp>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            var err = Convert_v1_Carp_To_testapigroup_Carp(Ꮡ((inΔ1.ValueSlot), i), Ꮡ((outΔ1.ValueSlot), i), s); if (err != nil) {
                return err;
            }
        }
    } else {
        @out.Items = default;
    }
    return default;
}

public static error Convert_v1_CarpList_To_testapigroup_CarpList(ж<CarpList> @in, ж<testapigroup.CarpList> @out, conversion.Scope s) {
    return autoConvert_v1_CarpList_To_testapigroup_CarpList(@in, @out, s);
}

internal static error autoConvert_testapigroup_CarpList_To_v1_CarpList(ж<testapigroup.CarpList> Ꮡin, ж<CarpList> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ListMeta = @in.ListMeta;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Carp>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            var err = Convert_testapigroup_Carp_To_v1_Carp(Ꮡ((inΔ1.ValueSlot), i), Ꮡ((outΔ1.ValueSlot), i), s); if (err != nil) {
                return err;
            }
        }
    } else {
        @out.Items = default;
    }
    return default;
}

public static error Convert_testapigroup_CarpList_To_v1_CarpList(ж<testapigroup.CarpList> @in, ж<CarpList> @out, conversion.Scope s) {
    return autoConvert_testapigroup_CarpList_To_v1_CarpList(@in, @out, s);
}

internal static error autoConvert_v1_CarpSpec_To_testapigroup_CarpSpec(ж<CarpSpec> Ꮡin, ref testapigroup.CarpSpec @out, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();

    @out.RestartPolicy = (testapigroup.RestartPolicy)(@string)@in.RestartPolicy;
    @out.TerminationGracePeriodSeconds = @in.TerminationGracePeriodSeconds;
    @out.ActiveDeadlineSeconds = @in.ActiveDeadlineSeconds;
    @out.NodeSelector = ~Ꮡin.ᏑNodeSelector;
    @out.ServiceAccountName = @in.ServiceAccountName;
    @out.NodeName = @in.NodeName;
    @out.Hostname = @in.Hostname;
    @out.Subdomain = @in.Subdomain;
    @out.SchedulerName = @in.SchedulerName;
    return default;
}

public static error Convert_v1_CarpSpec_To_testapigroup_CarpSpec(ж<CarpSpec> @in, ж<testapigroup.CarpSpec> @out, conversion.Scope s) {
    return autoConvert_v1_CarpSpec_To_testapigroup_CarpSpec(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_testapigroup_CarpSpec_To_v1_CarpSpec(ж<testapigroup.CarpSpec> Ꮡin, ref CarpSpec @out, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();

    @out.RestartPolicy = (RestartPolicy)(@string)@in.RestartPolicy;
    @out.TerminationGracePeriodSeconds = @in.TerminationGracePeriodSeconds;
    @out.ActiveDeadlineSeconds = @in.ActiveDeadlineSeconds;
    @out.NodeSelector = ~Ꮡin.ᏑNodeSelector;
    @out.ServiceAccountName = @in.ServiceAccountName;
    @out.NodeName = @in.NodeName;
    @out.Hostname = @in.Hostname;
    @out.Subdomain = @in.Subdomain;
    @out.SchedulerName = @in.SchedulerName;
    return default;
}

public static error Convert_testapigroup_CarpSpec_To_v1_CarpSpec(ж<testapigroup.CarpSpec> @in, ж<CarpSpec> @out, conversion.Scope s) {
    return autoConvert_testapigroup_CarpSpec_To_v1_CarpSpec(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_v1_CarpStatus_To_testapigroup_CarpStatus(ж<CarpStatus> @in, ref testapigroup.CarpStatus @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<CarpStatus, testapigroup.CarpStatus>();
    return default;
}

public static error Convert_v1_CarpStatus_To_testapigroup_CarpStatus(ж<CarpStatus> @in, ж<testapigroup.CarpStatus> @out, conversion.Scope s) {
    return autoConvert_v1_CarpStatus_To_testapigroup_CarpStatus(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_testapigroup_CarpStatus_To_v1_CarpStatus(ж<testapigroup.CarpStatus> @in, ref CarpStatus @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<testapigroup.CarpStatus, CarpStatus>();
    return default;
}

public static error Convert_testapigroup_CarpStatus_To_v1_CarpStatus(ж<testapigroup.CarpStatus> @in, ж<CarpStatus> @out, conversion.Scope s) {
    return autoConvert_testapigroup_CarpStatus_To_v1_CarpStatus(@in, ref (@out).DerefOrNull(), s);
}

} // end v1_package
