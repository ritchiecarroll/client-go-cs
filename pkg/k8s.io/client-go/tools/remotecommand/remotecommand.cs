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

namespace go.k8s.io.client_go.tools;

using context = context_package;
using io = io_package;
using http = global::go.net.http_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.streaming.pkg;
using global::go.net;
using logr = github.com.go_logr.logr_package;

partial class remotecommand_package {

partial struct StreamOptions {
    public io.Reader Stdin;
    public io.Writer Stdout;
    public io.Writer Stderr;
    public bool Tty;
    public TerminalSizeQueue TerminalSizeQueue;
}

partial interface Executor {
    error Stream(StreamOptions options);
    error StreamWithContext(context.Context ctx, StreamOptions options);
}

partial interface streamCreator {
    (httpstream.Stream, error) CreateStream(http.Header headers);
}

partial interface streamProtocolHandler {
    error stream(logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready);
}

} // end remotecommand_package
