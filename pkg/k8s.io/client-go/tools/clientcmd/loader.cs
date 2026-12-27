/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using fmt = fmt_package;
using os = os_package;
using filepath = path.filepath_package;
using reflect = reflect_package;
using goruntime = runtime_package;
using strings = strings_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using utilerrors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using clientcmdlatest = global::go.k8s.io.client_go.tools.clientcmd.api.latest_package;
using homedir = global::go.k8s.io.client_go.util.homedir_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using errors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using fs = global::go.io.fs_package;
using global::go.io;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.klog.v2;
using path;
using rest = global::go.k8s.io.client_go.rest_package;

partial class clientcmd_package {

public static readonly @string RecommendedConfigPathFlag = "kubeconfig"u8;
public static readonly @string RecommendedConfigPathEnvVar = "KUBECONFIG"u8;
public static readonly @string RecommendedHomeDir = ".kube"u8;
public static readonly @string RecommendedFileName = "config"u8;
public static readonly @string RecommendedSchemaName = "schema"u8;

public static readonly ж<@string> ᏑRecommendedConfigDir = new StaticBox<@string>(default(@string));
public static ref @string RecommendedConfigDir => ref ((StaticBox<@string>)ᏑRecommendedConfigDir).ValueSlot;
internal static void initᴛRecommendedConfigDir() { RecommendedConfigDir = filepath.Join(homedir.HomeDir(), RecommendedHomeDir); }
public static readonly ж<@string> ᏑRecommendedHomeFile = new StaticBox<@string>(default(@string));
public static ref @string RecommendedHomeFile => ref ((StaticBox<@string>)ᏑRecommendedHomeFile).ValueSlot;
internal static void initᴛRecommendedHomeFile() { RecommendedHomeFile = filepath.Join(RecommendedConfigDir, RecommendedFileName); }
public static readonly ж<@string> ᏑRecommendedSchemaFile = new StaticBox<@string>(default(@string));
public static ref @string RecommendedSchemaFile => ref ((StaticBox<@string>)ᏑRecommendedSchemaFile).ValueSlot;
internal static void initᴛRecommendedSchemaFile() { RecommendedSchemaFile = filepath.Join(RecommendedConfigDir, RecommendedSchemaName); }

internal static map<@string, @string> currentMigrationRules() {
    @string oldRecommendedHomeFileName = default;
    if (goruntime.GOOS == "windows"u8) {
        oldRecommendedHomeFileName = RecommendedFileName;
    } else {
        oldRecommendedHomeFileName = ".kubeconfig";
    }
    var evalᴛ1 = os.Getenv("HOME");
    var evalᴛ2 = filepath.Join(evalᴛ1, RecommendedHomeDir, oldRecommendedHomeFileName);
    return new map<@string, @string>{
        [RecommendedHomeFile] = evalᴛ2
    };
}

partial interface ClientConfigLoader :
    ConfigAccess
{
    bool IsDefaultConfig(ж<restclient.Config> _);
    (ж<clientcmdapi.Config>, error) Load();
}

public delegate (ж<clientcmdapi.Config>, error) KubeconfigGetter();

partial struct ClientConfigGetter {
    internal KubeconfigGetter kubeconfigGetter;
}

internal static ClientConfigLoader _ᴛ2ʗ = new ClientConfigGetterжClientConfigLoader(Ꮡ(new ClientConfigGetter()));

internal static partial (ж<clientcmdapi.Config>, error) Load⁔(/*this*/ ref ClientConfigGetter g) {
    return g.kubeconfigGetter();
}

internal static slice<@string> GetLoadingPrecedence⁔(/*this*/ ref ClientConfigGetter g) {
    return default;
}
internal static partial (ж<clientcmdapi.Config>, error) GetStartingConfig⁔(/*this*/ ref ClientConfigGetter g) {
    return g.kubeconfigGetter();
}
internal static @string GetDefaultFilename⁔(/*this*/ ref ClientConfigGetter g) {
    return "";
}
internal static bool IsExplicitFile⁔(/*this*/ ref ClientConfigGetter g) {
    return false;
}
internal static @string GetExplicitFile⁔(/*this*/ ref ClientConfigGetter g) {
    return "";
}
internal static bool IsDefaultConfig⁔(/*this*/ ref ClientConfigGetter g, ж<restclient.Config> config) {
    return false;
}

partial struct ClientConfigLoadingRules {
    public @string ExplicitPath;
    public slice<@string> Precedence;
    public map<@string, @string> MigrationRules;
    public bool DoNotResolvePaths;
    public ClientConfig DefaultClientConfig;
    public bool WarnIfAllMissing;
    public WarningHandler Warner;
}

public delegate void WarningHandler(error _);

internal static partial void Warn⁔(/*this*/ WarningHandler handler, error err) {
    if (handler == nil) {
        klog.V(1).Info(err);
    } else {
        handler(err);
    }
}

partial struct MissingConfigError {
    public slice<@string> Missing;
}

internal static @string Error⁔(/*this*/ MissingConfigError c) {
    return fmt.Sprintf("Config not found: %s"u8, strings.Join(c.Missing, ", "));
}

internal static ClientConfigLoader _ᴛ3ʗ = new ClientConfigLoadingRulesжClientConfigLoader(Ꮡ(new ClientConfigLoadingRules()));

public static ж<ClientConfigLoadingRules> NewDefaultClientConfigLoadingRules() {
    var chain = slice<@string>([]);
    ref var warnIfAllMissing = ref heap<bool>(false, out var ᏑwarnIfAllMissing);

    @string envVarFiles = os.Getenv(RecommendedConfigPathEnvVar);
    if (len(envVarFiles) != 0) {
        var fileList = filepath.SplitList(envVarFiles);
        chain = appendꓸꓸꓸ(chain, deduplicate(fileList));
        warnIfAllMissing = true;
    } else {
        chain = append(chain, RecommendedHomeFile);
    }

    return Ꮡ(new ClientConfigLoadingRules(
        Precedence: chain,
        MigrationRules: currentMigrationRules(),
        WarnIfAllMissing: warnIfAllMissing
    ));
}

internal static (ж<clientcmdapi.Config>, error) Load⁔(/*this*/ ж<ClientConfigLoadingRules> Ꮡrules) {
    ref var rules = ref Ꮡrules.DerefOrNull();

    {
        var err = rules.Migrate(); if (err != nil) {
            return (default, err);
        }
    }

    var errlist = slice<error>([]);
    var missingList = slice<@string>([]);

    var kubeConfigFiles = slice<@string>([]);

    if (len(rules.ExplicitPath) > 0) {
        var (_, err) = os.Stat(rules.ExplicitPath); if (os.IsNotExist(err)) {
            return (default, err);
        }
        kubeConfigFiles = append(kubeConfigFiles, rules.ExplicitPath);
    } else {
        kubeConfigFiles = appendꓸꓸꓸ(kubeConfigFiles, rules.Precedence);
    }

    var kubeconfigs = slice<ж<clientcmdapi.Config>>([]);
    foreach (var (_, filename) in range(kubeConfigFiles)) {
        if (len(filename) == 0) {
            continue;
        }

        var (configΔ1, err) = LoadFromFile(filename);

        if (os.IsNotExist(err)) {
            missingList = append(missingList, filename);
            continue;
        }

        if (err != nil) {
            errlist = append(errlist, fmt.Errorf("error loading config file \"%s\": %v"u8, filename, err));
            continue;
        }

        kubeconfigs = append(kubeconfigs, configΔ1);
    }

    if (rules.WarnIfAllMissing && len(missingList) > 0 && len(kubeconfigs) == 0) {
        rules.Warner.Warn(new MissingConfigError(Missing: missingList));
    }

    var mapConfig = clientcmdapi.NewConfig();

    foreach (var (_, kubeconfig) in range(kubeconfigs)) {
        var err = merge(mapConfig, kubeconfig); if (err != nil) {
            return (default, err);
        }
    }

    var nonMapConfig = clientcmdapi.NewConfig();
    for (nint i = len(kubeconfigs) - 1; i >= 0; i--) {
        var kubeconfig = kubeconfigs[i];
        var err = merge(nonMapConfig, kubeconfig); if (err != nil) {
            return (default, err);
        }
    }

    var config = clientcmdapi.NewConfig();
    {
        var err = merge(config, mapConfig); if (err != nil) {
            return (default, err);
        }
    }
    {
        var err = merge(config, nonMapConfig); if (err != nil) {
            return (default, err);
        }
    }

    if (Ꮡrules.ResolvePaths()) {
        var err = ResolveLocalPaths(config); if (err != nil) {
            errlist = append(errlist, err);
        }
    }
    return (config, utilerrors.NewAggregate(errlist));
}

internal static error Migrate⁔(/*this*/ ref ClientConfigLoadingRules rules) {
    if (rules.MigrationRules == nil) {
        return default;
    }

    foreach (var (destination, source) in rules.MigrationRules) {
        var (_, errΔ1) = os.Stat(destination); if (errΔ1 == nil) {
            continue;
        } else if (os.IsPermission(errΔ1)) {
            continue;
        } else if (!os.IsNotExist(errΔ1)) {
            return errΔ1;
        }

        var (sourceInfo, err) = os.Stat(source);
        if (err != nil) {
            if (os.IsNotExist(err) || os.IsPermission(err)) {
                continue;
            }

            return err;
        } else if (sourceInfo.IsDir()) {
            return fmt.Errorf("cannot migrate %v to %v because it is a directory"u8, source, destination);
        }

        (var data, err) = os.ReadFile(source);
        if (err != nil) {
            return err;
        }
        err = os.WriteFile(destination, data, (fs.FileMode)(sourceInfo.Mode().Perm() & 438));
        if (err != nil) {
            return err;
        }
    }

    return default;
}

internal static slice<@string> GetLoadingPrecedence⁔(/*this*/ ref ClientConfigLoadingRules rules) {
    if (len(rules.ExplicitPath) > 0) {
        return [rules.ExplicitPath];
    }

    var precedence = new slice<@string>(len(rules.Precedence));
    copy(precedence, rules.Precedence);
    return precedence;
}

internal static partial (ж<clientcmdapi.Config>, error) GetStartingConfig⁔(/*this*/ ж<ClientConfigLoadingRules> Ꮡrules) {
    var clientConfig = NewNonInteractiveDeferredLoadingClientConfig(new ClientConfigLoadingRulesжClientConfigLoader(Ꮡrules), Ꮡ(new ConfigOverrides()));
    ref var rawConfig = ref heap<clientcmdapi.Config>(out var ᏑrawConfig);
    (rawConfig, var err) = clientConfig.RawConfig();
    if (os.IsNotExist(err)) {
        return (clientcmdapi.NewConfig(), default);
    }
    if (err != nil) {
        return (default, err);
    }

    return (ᏑrawConfig, default);
}

internal static @string GetDefaultFilename⁔(/*this*/ ref ClientConfigLoadingRules rules) {
    if (rules.IsExplicitFile()) {
        return rules.GetExplicitFile();
    }
    foreach (var (_, filename) in range(rules.GetLoadingPrecedence())) {
        var (_, err) = os.Stat(filename); if (err == nil) {
            return filename;
        }
    }
    if (len(rules.Precedence) > 0) {
        return rules.Precedence[0];
    }
    return "";
}

internal static bool IsExplicitFile⁔(/*this*/ ref ClientConfigLoadingRules rules) {
    return len(rules.ExplicitPath) > 0;
}

internal static @string GetExplicitFile⁔(/*this*/ ref ClientConfigLoadingRules rules) {
    return rules.ExplicitPath;
}

internal static partial bool IsDefaultConfig⁔(/*this*/ ref ClientConfigLoadingRules rules, ж<restclient.Config> config) {
    if (rules.DefaultClientConfig == nil) {
        return false;
    }
    var (defaultConfig, err) = rules.DefaultClientConfig.ClientConfig();
    if (err != nil) {
        return false;
    }
    return reflect.DeepEqual(config.OrTypedNil(), defaultConfig.OrTypedNil());
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object configLoadedFromFileˢ = (@string)"Config loaded from file: "u8;

public static (ж<clientcmdapi.Config>, error) LoadFromFile(@string filename) {
    var (kubeconfigBytes, err) = os.ReadFile(filename);
    if (err != nil) {
        return (default, err);
    }
    (var config, err) = Load(kubeconfigBytes);
    if (err != nil) {
        return (default, err);
    }
    klog.V(6).Infoln(configLoadedFromFileˢ, filename);

    foreach (var (key, obj) in config.AuthInfos) {
        obj.LocationOfOrigin = filename;
        config.AuthInfos[key] = obj;
    }
    foreach (var (key, obj) in config.Clusters) {
        obj.LocationOfOrigin = filename;
        config.Clusters[key] = obj;
    }
    foreach (var (key, obj) in config.Contexts) {
        obj.LocationOfOrigin = filename;
        config.Contexts[key] = obj;
    }

    if (config.AuthInfos == nil) {
        config.AuthInfos = new map<@string, ж<clientcmdapi.AuthInfo>>{};
    }
    if (config.Clusters == nil) {
        config.Clusters = new map<@string, ж<clientcmdapi.Cluster>>{};
    }
    if (config.Contexts == nil) {
        config.Contexts = new map<@string, ж<clientcmdapi.Context>>{};
    }

    return (config, default);
}

public static partial (ж<clientcmdapi.Config>, error) Load(slice<byte> data) {
    var config = clientcmdapi.NewConfig();
    if (len(data) == 0) {
        return (config, default);
    }
    var (decoded, _, err) = clientcmdlatest.Codec.Decode(data, Ꮡ(new schema.GroupVersionKind(Version: clientcmdlatest.Version, Kind: "Config")), new clientcmdapi.ConfigжObject(config));
    if (err != nil) {
        return (default, err);
    }
    return (decoded._<ж<clientcmdapi.Config>>(), default);
}

public static error WriteToFile(clientcmdapi.Config config, @string filename) {
    var (content, err) = Write(config);
    if (err != nil) {
        return err;
    }
    @string dir = filepath.Dir(filename);
    var (_, errΔ1) = os.Stat(dir); if (os.IsNotExist(errΔ1)) {
        errΔ1 = os.MkdirAll(dir, 493); if (errΔ1 != nil) {
            return errΔ1;
        }
    }

    var errΔ2 = os.WriteFile(filename, content, 384); if (errΔ2 != nil) {
        return errΔ2;
    }
    return default;
}

internal static error lockFile(@string filename) {
    @string dir = filepath.Dir(filename);
    var (_, errΔ1) = os.Stat(dir); if (os.IsNotExist(errΔ1)) {
        errΔ1 = os.MkdirAll(dir, 493); if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    var (f, err) = os.OpenFile(lockName(filename), (nint)(os.O_CREATE | os.O_EXCL), 0);
    if (err != nil) {
        return err;
    }
    f.Close();
    return default;
}

internal static error unlockFile(@string filename) {
    return os.Remove(lockName(filename));
}

internal static @string lockName(@string filename) {
    return filename + ".lock"u8;
}

public static partial (slice<byte>, error) Write(clientcmdapi.Config configʗp) {
    ref var config = ref heap(configʗp, out var Ꮡconfig);

    return runtime.Encode(clientcmdlatest.Codec, new clientcmdapi.ConfigжObject(Ꮡconfig));
}

internal static bool ResolvePaths⁔(/*this*/ ClientConfigLoadingRules rules) {
    return !rules.DoNotResolvePaths;
}

public static error ResolveLocalPaths(ж<clientcmdapi.Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    foreach (var (_, cluster) in config.Clusters) {
        if (len(cluster.LocationOfOrigin) == 0) {
            continue;
        }
        var (@base, err) = filepath.Abs(filepath.Dir(cluster.LocationOfOrigin));
        if (err != nil) {
            return fmt.Errorf("could not determine the absolute path of config file %s: %v"u8, cluster.LocationOfOrigin, err);
        }

        var errΔ1 = ResolvePaths(GetClusterFileReferences(cluster), @base); if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    foreach (var (_, authInfo) in config.AuthInfos) {
        if (len(authInfo.LocationOfOrigin) == 0) {
            continue;
        }
        var (@base, err) = filepath.Abs(filepath.Dir(authInfo.LocationOfOrigin));
        if (err != nil) {
            return fmt.Errorf("could not determine the absolute path of config file %s: %v"u8, authInfo.LocationOfOrigin, err);
        }

        var errΔ1 = ResolvePaths(GetAuthInfoFileReferences(authInfo), @base); if (errΔ1 != nil) {
            return errΔ1;
        }
    }

    return default;
}

public static error RelativizeClusterLocalPaths(ж<clientcmdapi.Cluster> Ꮡcluster) {
    ref var cluster = ref Ꮡcluster.DerefOrNull();

    if (len(cluster.LocationOfOrigin) == 0) {
        return fmt.Errorf("no location of origin for %s"u8, cluster.Server);
    }
    var (@base, err) = filepath.Abs(filepath.Dir(cluster.LocationOfOrigin));
    if (err != nil) {
        return fmt.Errorf("could not determine the absolute path of config file %s: %v"u8, cluster.LocationOfOrigin, err);
    }

    var errΔ1 = ResolvePaths(GetClusterFileReferences(Ꮡcluster), @base); if (errΔ1 != nil) {
        return errΔ1;
    }
    var errΔ2 = RelativizePathWithNoBacksteps(GetClusterFileReferences(Ꮡcluster), @base); if (errΔ2 != nil) {
        return errΔ2;
    }

    return default;
}

public static error RelativizeAuthInfoLocalPaths(ж<clientcmdapi.AuthInfo> ᏑauthInfo) {
    ref var authInfo = ref ᏑauthInfo.DerefOrNull();

    if (len(authInfo.LocationOfOrigin) == 0) {
        return fmt.Errorf("no location of origin for %v"u8, ᏑauthInfo.OrTypedNil());
    }
    var (@base, err) = filepath.Abs(filepath.Dir(authInfo.LocationOfOrigin));
    if (err != nil) {
        return fmt.Errorf("could not determine the absolute path of config file %s: %v"u8, authInfo.LocationOfOrigin, err);
    }

    var errΔ1 = ResolvePaths(GetAuthInfoFileReferences(ᏑauthInfo), @base); if (errΔ1 != nil) {
        return errΔ1;
    }
    var errΔ2 = RelativizePathWithNoBacksteps(GetAuthInfoFileReferences(ᏑauthInfo), @base); if (errΔ2 != nil) {
        return errΔ2;
    }

    return default;
}

public static error RelativizeConfigPaths(ж<clientcmdapi.Config> config, @string @base) {
    return RelativizePathWithNoBacksteps(GetConfigFileReferences(config), @base);
}

public static error ResolveConfigPaths(ж<clientcmdapi.Config> config, @string @base) {
    return ResolvePaths(GetConfigFileReferences(config), @base);
}

public static slice<ж<@string>> GetConfigFileReferences(ж<clientcmdapi.Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var refs = slice<ж<@string>>([]);

    foreach (var (_, cluster) in config.Clusters) {
        refs = appendꓸꓸꓸ(refs, GetClusterFileReferences(cluster));
    }
    foreach (var (_, authInfo) in config.AuthInfos) {
        refs = appendꓸꓸꓸ(refs, GetAuthInfoFileReferences(authInfo));
    }

    return refs;
}

public static slice<ж<@string>> GetClusterFileReferences(ж<clientcmdapi.Cluster> cluster) {
    return [cluster.ᏑCertificateAuthority];
}

public static slice<ж<@string>> GetAuthInfoFileReferences(ж<clientcmdapi.AuthInfo> ᏑauthInfo) {
    ref var authInfo = ref ᏑauthInfo.DerefOrNull();

    var s = slice<ж<@string>>([ᏑauthInfo.ᏑClientCertificate, ᏑauthInfo.ᏑClientKey, ᏑauthInfo.ᏑTokenFile]);
    if (authInfo.Exec != nil && strings.ContainsRune(authInfo.Exec.Command, filepath.Separator)) {
        s = append(s, authInfo.Exec.ᏑCommand);
    }
    return s;
}

public static error ResolvePaths(slice<ж<@string>> refs, @string @base) {
    foreach (var (_, @ref) in range(refs)) {
        if (len(@ref.Value) > 0) {
            if (!filepath.IsAbs(@ref.Value)) {
                @ref.Value = filepath.Join(@base, @ref.Value);
            }
        }
    }
    return default;
}

public static error RelativizePathWithNoBacksteps(slice<ж<@string>> refs, @string @base) {
    foreach (var (_, @ref) in range(refs)) {
        if (len(@ref.Value) > 0) {
            var (rel, err) = MakeRelative(@ref.Value, @base);
            if (err != nil) {
                return err;
            }

            if (strings.HasPrefix(rel, "../") || strings.HasPrefix(rel, ".."u8 + ((@string)(rune)os.PathSeparator))) {
                if (filepath.IsAbs(@ref.Value)) {
                    continue;
                }

                return fmt.Errorf("%v requires backsteps and is not absolute"u8, @ref.Value);
            }

            @ref.Value = rel;
        }
    }
    return default;
}

public static (@string, error) MakeRelative(@string path, @string @base) {
    if (len(path) > 0) {
        var (rel, err) = filepath.Rel(@base, path);
        if (err != nil) {
            return (path, err);
        }
        return (rel, default);
    }
    return (path, default);
}

internal static slice<@string> deduplicate(slice<@string> s) {
    var encountered = new map<@string, bool>{};
    var ret = new slice<@string>(0);
    foreach (var i in range(len(s))) {
        if (encountered[s[i]]) {
            continue;
        }
        encountered[s[i]] = true;
        ret = append(ret, s[i]);
    }
    return ret;
}

} // end clientcmd_package
