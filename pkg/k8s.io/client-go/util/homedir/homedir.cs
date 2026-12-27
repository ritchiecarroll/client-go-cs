/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

using os = os_package;
using filepath = path.filepath_package;
using runtime = runtime_package;
using fs = go.io.fs_package;
using go.io;
using path;

partial class homedir_package {

public static @string HomeDir() {
    if (runtime.GOOS == "windows"u8) {
        @string home = os.Getenv("HOME");
        @string homeDriveHomePath = "";
        @string homeDrive = os.Getenv("HOMEDRIVE");
        @string homePath = os.Getenv("HOMEPATH"); if (len(homeDrive) > 0 && len(homePath) > 0) {
            homeDriveHomePath = homeDrive + homePath;
        }
        @string userProfile = os.Getenv("USERPROFILE");

        foreach (var (_, p) in range(slice<@string>([home, homeDriveHomePath, userProfile]))) {
            if (len(p) == 0) {
                continue;
            }
            var (_, err) = os.Stat(filepath.Join(p, ".kube", "config")); if (err != nil) {
                continue;
            }
            return p;
        }

        @string firstSetPath = "";
        @string firstExistingPath = "";

        foreach (var (_, p) in range(slice<@string>([home, userProfile, homeDriveHomePath]))) {
            if (len(p) == 0) {
                continue;
            }
            if (len(firstSetPath) == 0) {
                firstSetPath = p;
            }
            var (info, err) = os.Stat(p);
            if (err != nil) {
                continue;
            }
            if (len(firstExistingPath) == 0) {
                firstExistingPath = p;
            }
            if (info.IsDir() && (fs.FileMode)(info.Mode().Perm() & ((fs.FileMode)((uint32)1 << (int)((nuint)7)))) != 0) {
                return p;
            }
        }

        if (len(firstExistingPath) > 0) {
            return firstExistingPath;
        }

        if (len(firstSetPath) > 0) {
            return firstSetPath;
        }

        return "";
    }
    return os.Getenv("HOME");
}

} // end homedir_package
