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

namespace go.k8s.io.client_go.scale.scheme;

using @unsafe = unsafe_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using scheme = global::go.k8s.io.client_go.scale.scheme_package;
using System.Runtime.CompilerServices;
using global::go.k8s.io.apimachinery.pkg;

partial class extensionsv1beta1_package {

internal static void initΔ1() {
    localSchemeBuilder.Register(RegisterConversions);
}

public static error RegisterConversions(ж<runtime.Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddGeneratedConversionFunc((ж<v1beta1.Scale>)nil, (ж<scheme.Scale>)nil, [GoFunc("RegisterConversions.func1")] (any a, any b, conversion.Scope scope) => Convert_v1beta1_Scale_To_scheme_Scale(a._<ж<v1beta1.Scale>>(), b._<ж<scheme.Scale>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<scheme.Scale>)nil, (ж<v1beta1.Scale>)nil, [GoFunc("RegisterConversions.func2")] (any a, any b, conversion.Scope scope) => Convert_scheme_Scale_To_v1beta1_Scale(a._<ж<scheme.Scale>>(), b._<ж<v1beta1.Scale>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<v1beta1.ScaleSpec>)nil, (ж<scheme.ScaleSpec>)nil, [GoFunc("RegisterConversions.func3")] (any a, any b, conversion.Scope scope) => Convert_v1beta1_ScaleSpec_To_scheme_ScaleSpec(a._<ж<v1beta1.ScaleSpec>>(), b._<ж<scheme.ScaleSpec>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddGeneratedConversionFunc((ж<scheme.ScaleSpec>)nil, (ж<v1beta1.ScaleSpec>)nil, [GoFunc("RegisterConversions.func4")] (any a, any b, conversion.Scope scope) => Convert_scheme_ScaleSpec_To_v1beta1_ScaleSpec(a._<ж<scheme.ScaleSpec>>(), b._<ж<v1beta1.ScaleSpec>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<scheme.ScaleStatus>)nil, (ж<v1beta1.ScaleStatus>)nil, [MethodImpl(MethodImplOptions.NoInlining), GoFunc("RegisterConversions.func5")] (any a, any b, conversion.Scope scope) => Convert_scheme_ScaleStatus_To_v1beta1_ScaleStatus(a._<ж<scheme.ScaleStatus>>(), b._<ж<v1beta1.ScaleStatus>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<v1beta1.ScaleStatus>)nil, (ж<scheme.ScaleStatus>)nil, [GoFunc("RegisterConversions.func6")] (any a, any b, conversion.Scope scope) => Convert_v1beta1_ScaleStatus_To_scheme_ScaleStatus(a._<ж<v1beta1.ScaleStatus>>(), b._<ж<scheme.ScaleStatus>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error autoConvert_v1beta1_Scale_To_scheme_Scale(ж<v1beta1.Scale> Ꮡin, ж<scheme.Scale> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ObjectMeta = @in.ObjectMeta;
    {
        var err = Convert_v1beta1_ScaleSpec_To_scheme_ScaleSpec(Ꮡin.ᏑSpec, Ꮡout.ᏑSpec, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_v1beta1_ScaleStatus_To_scheme_ScaleStatus(Ꮡin.ᏑStatus, Ꮡout.ᏑStatus, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error Convert_v1beta1_Scale_To_scheme_Scale(ж<v1beta1.Scale> @in, ж<scheme.Scale> @out, conversion.Scope s) {
    return autoConvert_v1beta1_Scale_To_scheme_Scale(@in, @out, s);
}

internal static error autoConvert_scheme_Scale_To_v1beta1_Scale(ж<scheme.Scale> Ꮡin, ж<v1beta1.Scale> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.ObjectMeta = @in.ObjectMeta;
    {
        var err = Convert_scheme_ScaleSpec_To_v1beta1_ScaleSpec(Ꮡin.ᏑSpec, Ꮡout.ᏑSpec, s); if (err != nil) {
            return err;
        }
    }
    {
        var err = Convert_scheme_ScaleStatus_To_v1beta1_ScaleStatus(Ꮡin.ᏑStatus, Ꮡout.ᏑStatus, s); if (err != nil) {
            return err;
        }
    }
    return default;
}

public static error Convert_scheme_Scale_To_v1beta1_Scale(ж<scheme.Scale> @in, ж<v1beta1.Scale> @out, conversion.Scope s) {
    return autoConvert_scheme_Scale_To_v1beta1_Scale(@in, @out, s);
}

internal static error autoConvert_v1beta1_ScaleSpec_To_scheme_ScaleSpec(ж<v1beta1.ScaleSpec> @in, ref scheme.ScaleSpec @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<v1beta1.ScaleSpec, scheme.ScaleSpec>();
    return default;
}

public static error Convert_v1beta1_ScaleSpec_To_scheme_ScaleSpec(ж<v1beta1.ScaleSpec> @in, ж<scheme.ScaleSpec> @out, conversion.Scope s) {
    return autoConvert_v1beta1_ScaleSpec_To_scheme_ScaleSpec(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_scheme_ScaleSpec_To_v1beta1_ScaleSpec(ж<scheme.ScaleSpec> @in, ref v1beta1.ScaleSpec @out, conversion.Scope s) {
    @out = ~@in.Reinterpret<scheme.ScaleSpec, v1beta1.ScaleSpec>();
    return default;
}

public static error Convert_scheme_ScaleSpec_To_v1beta1_ScaleSpec(ж<scheme.ScaleSpec> @in, ж<v1beta1.ScaleSpec> @out, conversion.Scope s) {
    return autoConvert_scheme_ScaleSpec_To_v1beta1_ScaleSpec(@in, ref (@out).DerefOrNull(), s);
}

internal static error autoConvert_v1beta1_ScaleStatus_To_scheme_ScaleStatus(ref v1beta1.ScaleStatus @in, ref scheme.ScaleStatus @out, conversion.Scope s) {
    @out.Replicas = @in.Replicas;
    return default;
}

internal static error autoConvert_scheme_ScaleStatus_To_v1beta1_ScaleStatus(ref scheme.ScaleStatus @in, ref v1beta1.ScaleStatus @out, conversion.Scope s) {
    @out.Replicas = @in.Replicas;
    return default;
}

} // end extensionsv1beta1_package
