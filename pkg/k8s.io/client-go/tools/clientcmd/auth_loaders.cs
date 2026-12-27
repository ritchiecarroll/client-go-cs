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

using json = encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using os = os_package;
using term = golang.org.x.term_package;
using clientauth = global::go.k8s.io.client_go.tools.auth_package;
using auth = global::go.k8s.io.client_go.tools.auth_package;
using encoding;
using fs = global::go.io.fs_package;
using golang.org.x;

partial class clientcmd_package {

partial interface AuthLoader {
    (ж<clientauth.Info>, error) LoadAuth(@string path);
}

partial struct defaultAuthLoader {
}

internal static (ж<clientauth.Info>, error) LoadAuth⁔(/*this*/ ref defaultAuthLoader _, @string path) {
    return clientauth.LoadFromFile(path);
}

partial struct PromptingAuthLoader {
    internal io.Reader reader;
}

internal static (ж<clientauth.Info>, error) LoadAuth⁔(/*this*/ ref PromptingAuthLoader a, @string path) {
    var (_, errΔ1) = os.Stat(path); if (os.IsNotExist(errΔ1)) {
        var (authPtrΔ1, errΔ2) = a.Prompt();
        if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        ref var auth = ref heap<clientauth.Info>(authPtrΔ1.Value, out var Ꮡauth);
        (var data, errΔ2) = json.Marshal(auth);
        if (errΔ2 != nil) {
            return (Ꮡauth, errΔ2);
        }
        errΔ2 = os.WriteFile(path, data, 384);
        return (Ꮡauth, errΔ2);
    }
    var (authPtr, err) = clientauth.LoadFromFile(path);
    if (err != nil) {
        return (default, err);
    }
    return (authPtr, default);
}

internal static (ж<clientauth.Info>, error) Prompt⁔(/*this*/ ref PromptingAuthLoader a) {
    error err = default;
    var auth = Ꮡ(new clientauth.Info());
    (auth.User, err) = promptForString("Username", a.reader, true);
    if (err != nil) {
        return (default, err);
    }
    (auth.Password, err) = promptForString("Password", default, false);
    if (err != nil) {
        return (default, err);
    }
    return (auth, default);
}

internal static (@string result, error err) promptForString(@string field, io.Reader r, bool show) {
    ref var result = ref heap(new @string(), out var Ꮡresult);
    error err = default;

    fmt.Printf("Please enter %s: "u8, field);
    if (show) {
        (_, err) = fmt.Fscan(r, Ꮡresult);
    } else {
        slice<byte> data = default;
        if (term.IsTerminal((nint)os.Stdin.Fd())) {
            (data, err) = term.ReadPassword((nint)os.Stdin.Fd());
            result = (@string)data;
        } else {
            (result, error ᴛ1) = ("", fmt.Errorf("error reading input for %s"u8, field)); return (result, ᴛ1);
        }
    }
    return (result, err);
}

public static ж<PromptingAuthLoader> NewPromptingAuthLoader(io.Reader reader) {
    return Ꮡ(new PromptingAuthLoader(reader));
}

public static AuthLoader NewDefaultAuthLoader() {
    return new defaultAuthLoaderжAuthLoader(Ꮡ(new defaultAuthLoader()));
}

} // end clientcmd_package
