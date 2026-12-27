/*
Copyright 2020 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools.auth;

using errors = errors_package;
using fmt = fmt_package;
using os = os_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using clientauthentication = global::go.k8s.io.client_go.pkg.apis.clientauthentication_package;
using install = global::go.k8s.io.client_go.pkg.apis.clientauthentication.install_package;
using rest = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.pkg.apis;
using global::go.k8s.io.client_go.pkg.apis.clientauthentication;

partial class exec_package {

internal static readonly @string execInfoEnv = "KUBERNETES_EXEC_INFO"u8;

internal static ж<runtime.Scheme> scheme = runtime.NewScheme();
internal static serializer.CodecFactory codecs = serializer.NewCodecFactory(scheme);

internal static void init() {
    install.Install(scheme);
}

public static (runtime.Object, ж<rest.Config>, error) LoadExecCredentialFromEnv() {
    @string env = os.Getenv(execInfoEnv);
    if (env == ""u8) {
        return (default, default, errors.New("KUBERNETES_EXEC_INFO env var is unset or empty"));
    }
    return LoadExecCredential(slice<byte>(env));
}

public static partial (runtime.Object, ж<rest.Config>, error) LoadExecCredential(slice<byte> data) {
    var (obj, gvk, err) = codecs.UniversalDeserializer().Decode(data, nil, default);
    if (err != nil) {
        return (default, default, fmt.Errorf("decode: %w"u8, err));
    }

    var expectedGK = new schema.GroupKind(
        Group: clientauthentication.SchemeGroupVersion.Group,
        Kind: "ExecCredential"
    );
    if (gvk.GroupKind() != expectedGK) {
        return (default, default, fmt.Errorf(
            "invalid group/kind: wanted %s, got %s"u8,
            expectedGK.String(),
            gvk.GroupKind().String()));
    }

    ref var execCredential = ref heap(new clientauthentication.ExecCredential(), out var ᏑexecCredential);
    var errΔ1 = scheme.Convert(obj, ᏑexecCredential, default); if (errΔ1 != nil) {
        return (default, default, fmt.Errorf("cannot convert to ExecCredential: %w"u8, errΔ1));
    }

    if (execCredential.Spec.Cluster == nil) {
        return (default, default, errors.New("ExecCredential does not contain cluster information"));
    }

    (var restConfig, err) = rest.ExecClusterToConfig(execCredential.Spec.Cluster);
    if (err != nil) {
        return (default, default, fmt.Errorf("cannot create rest.Config: %w"u8, err));
    }

    return (obj, restConfig, default);
}

} // end exec_package
