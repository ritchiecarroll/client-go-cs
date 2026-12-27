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

using errors = errors_package;
using os = os_package;
using filepath = path.filepath_package;
using reflect = reflect_package;
using sort = sort_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using fs = global::go.io.fs_package;
using global::go.k8s.io.klog.v2;
using path;
using rest = global::go.k8s.io.client_go.rest_package;

partial class clientcmd_package {

partial interface ConfigAccess {
    slice<@string> GetLoadingPrecedence();
    (ж<clientcmdapi.Config>, error) GetStartingConfig();
    @string GetDefaultFilename();
    bool IsExplicitFile();
    @string GetExplicitFile();
}

partial struct PathOptions {
    public @string GlobalFile;
    public @string EnvVar;
    public @string ExplicitFileFlag;
    public @string GlobalFileSubpath;
    public ж<ClientConfigLoadingRules> LoadingRules;
}

public static readonly ж<bool> ᏑUseModifyConfigLock = new StaticBox<bool>(true);
public static ref bool UseModifyConfigLock => ref ((StaticBox<bool>)ᏑUseModifyConfigLock).ValueSlot;

internal static slice<@string> GetEnvVarFiles⁔(/*this*/ ref PathOptions o) {
    if (len(o.EnvVar) == 0) {
        return [];
    }

    @string envVarValue = os.Getenv(o.EnvVar);
    if (len(envVarValue) == 0) {
        return [];
    }

    var fileList = filepath.SplitList(envVarValue);
    return deduplicate(fileList);
}

internal static slice<@string> GetLoadingPrecedence⁔(/*this*/ ref PathOptions o) {
    if (o.IsExplicitFile()) {
        return slice<@string>([o.GetExplicitFile()]);
    }

    var envVarFiles = o.GetEnvVarFiles(); if (len(envVarFiles) > 0) {
        return envVarFiles;
    }
    return [o.GlobalFile];
}

internal static partial (ж<clientcmdapi.Config>, error) GetStartingConfig⁔(/*this*/ ref PathOptions o) {
    ref var loadingRules = ref heap<ClientConfigLoadingRules>(o.LoadingRules.Value, out var ᏑloadingRules);
    loadingRules.Precedence = o.GetLoadingPrecedence();

    var clientConfig = NewNonInteractiveDeferredLoadingClientConfig(new ClientConfigLoadingRulesжClientConfigLoader(ᏑloadingRules), Ꮡ(new ConfigOverrides()));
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

internal static @string GetDefaultFilename⁔(/*this*/ ref PathOptions o) {
    if (o.IsExplicitFile()) {
        return o.GetExplicitFile();
    }

    var envVarFiles = o.GetEnvVarFiles(); if (len(envVarFiles) > 0) {
        if (len(envVarFiles) == 1) {
            return envVarFiles[0];
        }

        foreach (var (_, envVarFile) in range(envVarFiles)) {
            var (_, err) = os.Stat(envVarFile); if (err == nil) {
                return envVarFile;
            }
        }

        return envVarFiles[len(envVarFiles) - 1];
    }

    return o.GlobalFile;
}

internal static bool IsExplicitFile⁔(/*this*/ ref PathOptions o) {
    return len(o.LoadingRules.ExplicitPath) > 0;
}

internal static @string GetExplicitFile⁔(/*this*/ ref PathOptions o) {
    return o.LoadingRules.ExplicitPath;
}

public static ж<PathOptions> NewDefaultPathOptions() {
    var evalᴛ1 = filepath.Join(RecommendedHomeDir, RecommendedFileName);
    var evalᴛ2 = NewDefaultClientConfigLoadingRules();
    var ret = Ꮡ(new PathOptions(
        GlobalFile: RecommendedHomeFile,
        EnvVar: RecommendedConfigPathEnvVar,
        ExplicitFileFlag: RecommendedConfigPathFlag,

        GlobalFileSubpath: evalᴛ1,

        LoadingRules: evalᴛ2
    ));
    ret.LoadingRules.DoNotResolvePaths = true;

    return ret;
}

public static error ModifyConfig(ConfigAccess configAccess, clientcmdapi.Config newConfig, bool relativizePaths) { GoFrame ᒐ = default; try {
    if (UseModifyConfigLock) {
        var possibleSources = configAccess.GetLoadingPrecedence();
        sort.Strings(possibleSources);
        foreach (var (_, filename) in range(possibleSources)) {
            var errΔ1 = lockFile(filename); if (errΔ1 != nil) {
                return errΔ1;
            }
            defer(unlockFile, filename, ref ᒐ);
        }
    }

    var (startingConfig, err) = configAccess.GetStartingConfig();
    if (err != nil) {
        return err;
    }

    if (reflect.DeepEqual(startingConfig.Value, newConfig)) {
        return default;
    }

    if (startingConfig.CurrentContext != newConfig.CurrentContext) {
        var errΔ2 = writeCurrentContext(configAccess, newConfig.CurrentContext); if (errΔ2 != nil) {
            return errΔ2;
        }
    }

    if (!reflect.DeepEqual(startingConfig.Preferences, newConfig.Preferences)) {
        var errΔ3 = writePreferences(configAccess, newConfig.Preferences); if (errΔ3 != nil) {
            return errΔ3;
        }
    }

    foreach (var (key, cluster) in newConfig.Clusters) {
        var (startingCluster, exists) = startingConfig.Clusters[key, ꟷ];
        if (!reflect.DeepEqual(cluster.OrTypedNil(), startingCluster.OrTypedNil()) || !exists) {
            @string destinationFile = cluster.LocationOfOrigin;
            if (len(destinationFile) == 0) {
                destinationFile = configAccess.GetDefaultFilename();
            }

            var (configToWrite, errΔ4) = getConfigFromFile(destinationFile);
            if (errΔ4 != nil) {
                return errΔ4;
            }
            ref var t = ref heap<clientcmdapi.Cluster>(cluster.Value, out var Ꮡt);

            configToWrite.Clusters[key] = Ꮡt;
            configToWrite.Clusters[key].LocationOfOrigin = destinationFile;
            if (relativizePaths) {
                var errΔ5 = RelativizeClusterLocalPaths(configToWrite.Clusters[key]); if (errΔ5 != nil) {
                    return errΔ5;
                }
            }

            var errΔ6 = WriteToFile(configToWrite.Value, destinationFile); if (errΔ6 != nil) {
                return errΔ6;
            }
        }
    }

    var seenConfigs = new map<@string, ж<clientcmdapi.Config>>{};

    foreach (var (key, context) in newConfig.Contexts) {
        var (startingContext, exists) = startingConfig.Contexts[key, ꟷ];
        if (!reflect.DeepEqual(context.OrTypedNil(), startingContext.OrTypedNil()) || !exists) {
            @string destinationFile = context.LocationOfOrigin;
            if (len(destinationFile) == 0) {
                destinationFile = configAccess.GetDefaultFilename();
            }

            var (configToWrite, seen) = seenConfigs[destinationFile, ꟷ];
            if (!seen) {
                error errΔ7 = default;
                (configToWrite, errΔ7) = getConfigFromFile(destinationFile);
                if (errΔ7 != nil) {
                    return errΔ7;
                }
                seenConfigs[destinationFile] = configToWrite;
            }

            configToWrite.Contexts[key] = context;
        }
    }

    foreach (var (destinationFile, configToWrite) in seenConfigs) {
        var errΔ8 = WriteToFile(configToWrite.Value, destinationFile); if (errΔ8 != nil) {
            return errΔ8;
        }
    }

    foreach (var (key, authInfo) in newConfig.AuthInfos) {
        var (startingAuthInfo, exists) = startingConfig.AuthInfos[key, ꟷ];
        if (!reflect.DeepEqual(authInfo.OrTypedNil(), startingAuthInfo.OrTypedNil()) || !exists) {
            @string destinationFile = authInfo.LocationOfOrigin;
            if (len(destinationFile) == 0) {
                destinationFile = configAccess.GetDefaultFilename();
            }

            var (configToWrite, errΔ9) = getConfigFromFile(destinationFile);
            if (errΔ9 != nil) {
                return errΔ9;
            }
            ref var t = ref heap<clientcmdapi.AuthInfo>(authInfo.Value, out var Ꮡt);
            configToWrite.AuthInfos[key] = Ꮡt;
            configToWrite.AuthInfos[key].LocationOfOrigin = destinationFile;
            if (relativizePaths) {
                var errΔ10 = RelativizeAuthInfoLocalPaths(configToWrite.AuthInfos[key]); if (errΔ10 != nil) {
                    return errΔ10;
                }
            }

            var errΔ11 = WriteToFile(configToWrite.Value, destinationFile); if (errΔ11 != nil) {
                return errΔ11;
            }
        }
    }

    foreach (var (key, cluster) in startingConfig.Clusters) {
        var (_, exists) = newConfig.Clusters[key, ꟷ]; if (!exists) {
            @string destinationFile = cluster.LocationOfOrigin;
            if (len(destinationFile) == 0) {
                destinationFile = configAccess.GetDefaultFilename();
            }

            var (configToWrite, errΔ12) = getConfigFromFile(destinationFile);
            if (errΔ12 != nil) {
                return errΔ12;
            }
            delete(configToWrite.Clusters, key);

            var errΔ13 = WriteToFile(configToWrite.Value, destinationFile); if (errΔ13 != nil) {
                return errΔ13;
            }
        }
    }

    foreach (var (key, context) in startingConfig.Contexts) {
        var (_, exists) = newConfig.Contexts[key, ꟷ]; if (!exists) {
            @string destinationFile = context.LocationOfOrigin;
            if (len(destinationFile) == 0) {
                destinationFile = configAccess.GetDefaultFilename();
            }

            var (configToWrite, errΔ14) = getConfigFromFile(destinationFile);
            if (errΔ14 != nil) {
                return errΔ14;
            }
            delete(configToWrite.Contexts, key);

            var errΔ15 = WriteToFile(configToWrite.Value, destinationFile); if (errΔ15 != nil) {
                return errΔ15;
            }
        }
    }

    foreach (var (key, authInfo) in startingConfig.AuthInfos) {
        var (_, exists) = newConfig.AuthInfos[key, ꟷ]; if (!exists) {
            @string destinationFile = authInfo.LocationOfOrigin;
            if (len(destinationFile) == 0) {
                destinationFile = configAccess.GetDefaultFilename();
            }

            var (configToWrite, errΔ16) = getConfigFromFile(destinationFile);
            if (errΔ16 != nil) {
                return errΔ16;
            }
            delete(configToWrite.AuthInfos, key);

            var errΔ17 = WriteToFile(configToWrite.Value, destinationFile); if (errΔ17 != nil) {
                return errΔ17;
            }
        }
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static restclient.AuthProviderConfigPersister PersisterForUser(ConfigAccess configAccess, @string user) {
    return new persisterжAuthProviderConfigPersister(Ꮡ(new persister(configAccess, user)));
}

partial struct persister {
    internal ConfigAccess configAccess;
    internal @string user;
}

internal static partial error Persist⁔(/*this*/ ref persister p, map<@string, @string> config) {
    var (newConfig, err) = p.configAccess.GetStartingConfig();
    if (err != nil) {
        return err;
    }
    var (authInfo, ok) = newConfig.AuthInfos[p.user, ꟷ];
    if (ok && authInfo.AuthProvider != nil) {
        authInfo.AuthProvider.Config = config;
        return ModifyConfig(p.configAccess, newConfig.Value, false);
    }
    return default;
}

internal static error writeCurrentContext(ConfigAccess configAccess, @string newCurrentContext) {
    {
        var (startingConfig, err) = configAccess.GetStartingConfig(); if (err != nil) {
            return err;
        } else if (startingConfig.CurrentContext == newCurrentContext) {
            return default;
        }
    }

    if (configAccess.IsExplicitFile()) {
        @string @file = configAccess.GetExplicitFile();
        var (currConfig, err) = getConfigFromFile(@file);
        if (err != nil) {
            return err;
        }
        currConfig.CurrentContext = newCurrentContext;
        var errΔ1 = WriteToFile(currConfig.Value, @file); if (errΔ1 != nil) {
            return errΔ1;
        }

        return default;
    }

    if (len(newCurrentContext) > 0) {
        @string destinationFile = configAccess.GetDefaultFilename();
        var (config, err) = getConfigFromFile(destinationFile);
        if (err != nil) {
            return err;
        }
        config.CurrentContext = newCurrentContext;

        var errΔ1 = WriteToFile(config.Value, destinationFile); if (errΔ1 != nil) {
            return errΔ1;
        }

        return default;
    }

    foreach (var (_, @file) in range(configAccess.GetLoadingPrecedence())) {
        var (_, err) = os.Stat(@file); if (err == nil) {
            var (currConfig, errΔ1) = getConfigFromFile(@file);
            if (errΔ1 != nil) {
                return errΔ1;
            }

            if (len(currConfig.CurrentContext) > 0) {
                currConfig.CurrentContext = newCurrentContext;
                var errΔ2 = WriteToFile(currConfig.Value, @file); if (errΔ2 != nil) {
                    return errΔ2;
                }

                return default;
            }
        }
    }

    return errors.New("no config found to write context");
}

internal static error writePreferences(ConfigAccess configAccess, clientcmdapi.Preferences newPrefs) {
    {
        var (startingConfig, err) = configAccess.GetStartingConfig(); if (err != nil) {
            return err;
        } else if (reflect.DeepEqual(startingConfig.Preferences, newPrefs)) {
            return default;
        }
    }

    if (configAccess.IsExplicitFile()) {
        @string @file = configAccess.GetExplicitFile();
        var (currConfig, err) = getConfigFromFile(@file);
        if (err != nil) {
            return err;
        }
        currConfig.Preferences = newPrefs;
        var errΔ1 = WriteToFile(currConfig.Value, @file); if (errΔ1 != nil) {
            return errΔ1;
        }

        return default;
    }

    foreach (var (_, @file) in range(configAccess.GetLoadingPrecedence())) {
        var (currConfig, err) = getConfigFromFile(@file);
        if (err != nil) {
            return err;
        }

        if (!reflect.DeepEqual(currConfig.Preferences, newPrefs)) {
            currConfig.Preferences = newPrefs;
            var errΔ1 = WriteToFile(currConfig.Value, @file); if (errΔ1 != nil) {
                return errΔ1;
            }

            return default;
        }
    }

    return errors.New("no config found to write preferences");
}

internal static (ж<clientcmdapi.Config>, error) getConfigFromFile(@string filename) {
    var (config, err) = LoadFromFile(filename);
    if (err != nil && !os.IsNotExist(err)) {
        return (default, err);
    }
    if (config == nil) {
        config = clientcmdapi.NewConfig();
    }
    return (config, default);
}

public static partial ж<clientcmdapi.Config> GetConfigFromFileOrDie(@string filename) {
    var (config, err) = getConfigFromFile(filename);
    if (err != nil) {
        klog.FatalDepth(1, err);
    }

    return config;
}

} // end clientcmd_package
