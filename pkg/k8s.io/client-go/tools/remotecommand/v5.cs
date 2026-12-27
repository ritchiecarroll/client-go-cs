/*
Copyright 2023 The Kubernetes Authors.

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

using klog = global::go.k8s.io.klog.v2.klog_package;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;

partial class remotecommand_package {

partial struct streamProtocolV5 {
    /*embed*/ internal ж<streamProtocolV4> streamProtocolV4;
}

internal static streamProtocolHandler _ᴛ6ʗ = new streamProtocolV5жstreamProtocolHandler(Ꮡ(new streamProtocolV5()));

internal static streamProtocolHandler newStreamProtocolV5(StreamOptions options) {
    return new streamProtocolV5жstreamProtocolHandler(Ꮡ(new streamProtocolV5(
        streamProtocolV4: newStreamProtocolV4(options)._<streamProtocolHandler, ж<streamProtocolV4>>()
    )));
}

internal static error stream⁔(/*this*/ ref streamProtocolV5 p, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) {
    return p.streamProtocolV4.stream(logger, conn, ready);
}

} // end remotecommand_package
