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

namespace go.k8s.io.apimachinery.pkg.util;

using errors = errors_package;
using net = go.net_package;
using reflect = reflect_package;
using strings = strings_package;
using syscall = syscall_package;
using go;

partial class net_package {

public static bool IPNetEqual(ж<net.IPNet> Ꮡipnet1, ж<net.IPNet> Ꮡipnet2) {
    ref var ipnet1 = ref Ꮡipnet1.DerefOrNull();
    ref var ipnet2 = ref Ꮡipnet2.DerefOrNull();

    if (Ꮡipnet1 == nil || Ꮡipnet2 == nil) {
        return false;
    }
    if (reflect.DeepEqual(ipnet1.Mask, ipnet2.Mask) && Ꮡipnet1.Contains(ipnet2.IP) && Ꮡipnet2.Contains(ipnet1.IP)) {
        return true;
    }
    return false;
}

public static bool IsConnectionReset(error err) {
    ref var errno = ref heap(new syscall.Errno(), out var Ꮡerrno);
    if (errors.As(err, Ꮡerrno)) {
        return errno == syscall.ECONNRESET;
    }
    return false;
}

public static partial bool IsHTTP2ConnectionLost(error err) {
    return err != nil && strings.Contains(err.Error(), "http2: client connection lost");
}

public static bool IsConnectionRefused(error err) {
    ref var errno = ref heap(new syscall.Errno(), out var Ꮡerrno);
    if (errors.As(err, Ꮡerrno)) {
        return errno == syscall.ECONNREFUSED;
    }
    return false;
}

} // end net_package
