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

namespace go.k8s.io.client_go.tools.clientcmd;

using base64 = encoding.base64_package;
using errors = errors_package;
using fmt = fmt_package;
using os = os_package;
using filepath = path.filepath_package;
using reflect = reflect_package;
using strings = strings_package;
using encoding;
using path;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class api_package {

internal static void init() {
    var (sDec, _) = base64.StdEncoding.DecodeString("REDACTED+");
    redactedBytes = slice<byte>((@string)sDec);
    (sDec, _) = base64.StdEncoding.DecodeString("DATA+OMITTED");
    dataOmittedBytes = slice<byte>((@string)sDec);
}

public static bool IsConfigEmpty(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    return len(config.AuthInfos) == 0 && len(config.Clusters) == 0 && len(config.Contexts) == 0 && len(config.CurrentContext) == 0 && len(config.Preferences.Extensions) == 0 && !config.Preferences.Colors && len(config.Extensions) == 0;
}

public static error MinifyConfig(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    if (len(config.CurrentContext) == 0) {
        return errors.New("current-context must exist in order to minify");
    }

    var (currContext, exists) = config.Contexts[config.CurrentContext, ꟷ];
    if (!exists) {
        return fmt.Errorf("cannot locate context %v"u8, config.CurrentContext);
    }

    var newContexts = new map<@string, ж<Context>>{};
    newContexts[config.CurrentContext] = currContext;

    var newClusters = new map<@string, ж<Cluster>>{};
    if (len(currContext.Cluster) > 0) {
        var (_, existsΔ1) = config.Clusters[currContext.Cluster, ꟷ]; if (!existsΔ1) {
            return fmt.Errorf("cannot locate cluster %v"u8, currContext.Cluster);
        }

        newClusters[currContext.Cluster] = config.Clusters[currContext.Cluster];
    }

    var newAuthInfos = new map<@string, ж<AuthInfo>>{};
    if (len(currContext.AuthInfo) > 0) {
        var (_, existsΔ2) = config.AuthInfos[currContext.AuthInfo, ꟷ]; if (!existsΔ2) {
            return fmt.Errorf("cannot locate user %v"u8, currContext.AuthInfo);
        }

        newAuthInfos[currContext.AuthInfo] = config.AuthInfos[currContext.AuthInfo];
    }

    config.AuthInfos = newAuthInfos;
    config.Clusters = newClusters;
    config.Contexts = newContexts;

    return default;
}

internal static slice<byte> dataOmittedBytes;
internal static slice<byte> redactedBytes;

public static void ShortenConfig(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    foreach (var (key, authInfo) in config.AuthInfos) {
        if (len(authInfo.ClientKeyData) > 0) {
            authInfo.ClientKeyData = dataOmittedBytes;
        }
        if (len(authInfo.ClientCertificateData) > 0) {
            authInfo.ClientCertificateData = dataOmittedBytes;
        }
        if (len(authInfo.Token) > 0) {
            authInfo.Token = "REDACTED";
        }
        config.AuthInfos[key] = authInfo;
    }
    foreach (var (key, cluster) in config.Clusters) {
        if (len(cluster.CertificateAuthorityData) > 0) {
            cluster.CertificateAuthorityData = dataOmittedBytes;
        }
        config.Clusters[key] = cluster;
    }
}

public static error FlattenConfig(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    foreach (var (key, authInfo) in config.AuthInfos) {
        var (baseDir, err) = MakeAbs(filepath.Dir(authInfo.LocationOfOrigin), "");
        if (err != nil) {
            return err;
        }

        var errΔ1 = FlattenContent(authInfo.ᏑClientCertificate, authInfo.ᏑClientCertificateData, baseDir); if (errΔ1 != nil) {
            return errΔ1;
        }
        var errΔ2 = FlattenContent(authInfo.ᏑClientKey, authInfo.ᏑClientKeyData, baseDir); if (errΔ2 != nil) {
            return errΔ2;
        }

        config.AuthInfos[key] = authInfo;
    }
    foreach (var (key, cluster) in config.Clusters) {
        var (baseDir, err) = MakeAbs(filepath.Dir(cluster.LocationOfOrigin), "");
        if (err != nil) {
            return err;
        }

        var errΔ1 = FlattenContent(cluster.ᏑCertificateAuthority, cluster.ᏑCertificateAuthorityData, baseDir); if (errΔ1 != nil) {
            return errΔ1;
        }

        config.Clusters[key] = cluster;
    }

    return default;
}

public static error FlattenContent(ж<@string> Ꮡpath, ж<slice<byte>> Ꮡcontents, @string baseDir) {
    ref var path = ref Ꮡpath.DerefOrNull();
    ref var contents = ref Ꮡcontents.DerefOrNull();

    if (len(path) != 0) {
        if (len(contents) > 0) {
            return errors.New("cannot have values for both path and contents");
        }

        error err = default;
        @string absPath = ResolvePath(path, baseDir);
        (contents, err) = os.ReadFile(absPath);
        if (err != nil) {
            return err;
        }

        path = "";
    }

    return default;
}

public static @string ResolvePath(@string path, @string @base) {
    if (len(path) > 0) {
        if (!filepath.IsAbs(path)) {
            return filepath.Join(@base, path);
        }
    }

    return path;
}

public static (@string, error) MakeAbs(@string path, @string @base) {
    if (filepath.IsAbs(path)) {
        return (path, default);
    }
    if (len(@base) == 0) {
        var (cwd, err) = os.Getwd();
        if (err != nil) {
            return ("", err);
        }
        @base = cwd;
    }
    return (filepath.Join(@base, path), default);
}

public static error RedactSecrets(ж<Config> config) {
    return redactSecrets(reflect.ValueOf(config.OrTypedNil()), false);
}

internal static error redactSecrets(reflect.Value curr, bool redact) {
    redactedBytes = slice<byte>("REDACTED"u8);
    if (!curr.IsValid()) {
        return default;
    }

    var actualCurrValue = curr;
    if (curr.Kind() == reflect.Ptr) {
        actualCurrValue = curr.Elem();
    }

    switch (actualCurrValue.Kind()) {
    case var ᴛ when ᴛ == reflect.Map: {
        foreach (var (_, v) in range(actualCurrValue.MapKeys())) {
            var err = redactSecrets(actualCurrValue.MapIndex(v), false);
            if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case var ᴛ when ᴛ == reflect.String: {
        if (redact) {
            if (!actualCurrValue.IsZero()) {
                actualCurrValue.SetString("REDACTED");
            }
        }
        return default;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (AreEqual(actualCurrValue.Type(), reflect.TypeOf(slice<byte>([]))) && redact) {
            if (!actualCurrValue.IsNil()) {
                actualCurrValue.SetBytes(redactedBytes);
            }
            return default;
        }
        for (nint i = 0; i < actualCurrValue.Len(); i++) {
            var err = redactSecrets(actualCurrValue.Index(i), false);
            if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        for (nint fieldIndex = 0; fieldIndex < actualCurrValue.NumField(); fieldIndex++) {
            var currFieldValue = actualCurrValue.Field(fieldIndex);
            var currFieldType = actualCurrValue.Type().Field(fieldIndex);
            @string currYamlTag = currFieldType.Tag.Get("datapolicy");
            @string currFieldTypeYamlName = strings.Split(currYamlTag, ",")[0];
            if (currFieldTypeYamlName != ""u8) {
                var err = redactSecrets(currFieldValue, true);
                if (err != nil) {
                    return err;
                }
            } else {
                var err = redactSecrets(currFieldValue, false);
                if (err != nil) {
                    return err;
                }
            }
        }
        return default;
    }
    default: {
        return default;
    }}

}

} // end api_package
