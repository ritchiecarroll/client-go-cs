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

global using ChannelType = go.k8s.io.streaming.pkg.httpstream.wsstream_package.ChannelType;
global using ChannelProtocolConfig = go.k8s.io.streaming.pkg.httpstream.wsstream_package.ChannelProtocolConfig;
global using Conn = go.k8s.io.streaming.pkg.httpstream.wsstream_package.Conn;
global using ReaderProtocolConfig = go.k8s.io.streaming.pkg.httpstream.wsstream_package.ReaderProtocolConfig;
global using Reader = go.k8s.io.streaming.pkg.httpstream.wsstream_package.Reader;

namespace go.k8s.io.apimachinery.pkg.util.httpstream;

using io = io_package;
using http = net.http_package;
using time = time_package;
using websocket = golang.org.x.net.websocket_package;
using klog = go.k8s.io.klog.v2.klog_package;
using streamws = go.k8s.io.streaming.pkg.httpstream.wsstream_package;
using go.k8s.io.klog.v2;
using golang.org.x.net;
using logr = github.com.go_logr.logr_package;
using net;
using wsstream = go.k8s.io.streaming.pkg.httpstream.wsstream_package;

partial class wsstream_package {

public static readonly @string WebSocketProtocolHeader = "Sec-Websocket-Protocol";
public static readonly @string ChannelWebSocketProtocol = "channel.k8s.io";
public static readonly @string Base64ChannelWebSocketProtocol = "base64.channel.k8s.io";

public static streamws.ChannelType IgnoreChannel => /* streamws.IgnoreChannel */ 0;
public static streamws.ChannelType ReadChannel => /* streamws.ReadChannel */ 1;
public static streamws.ChannelType WriteChannel => /* streamws.WriteChannel */ 2;
public static streamws.ChannelType ReadWriteChannel => /* streamws.ReadWriteChannel */ 3;

public static bool IsWebSocketRequest(ж<http.Request> req) {
    return streamws.IsWebSocketRequest(req);
}

public static bool IsWebSocketRequestWithStreamCloseProtocol(ж<http.Request> req) {
    return streamws.IsWebSocketRequestWithStreamCloseProtocol(req);
}

public static bool IsWebSocketRequestWithTunnelingProtocol(ж<http.Request> req) {
    return streamws.IsWebSocketRequestWithTunnelingProtocol(req);
}

public static void IgnoreReceives(ж<websocket.Conn> ws, time.Duration timeout) {
    streamws.IgnoreReceives(ws, timeout);
}

public static void IgnoreReceivesWithLogger(logr.Logger logger, ж<websocket.Conn> ws, time.Duration timeout) {
    streamws.IgnoreReceivesWithLogger(logger, ws, timeout);
}

public static map<@string, ChannelProtocolConfig> NewDefaultChannelProtocols(slice<ChannelType> channels) {
    return streamws.NewDefaultChannelProtocols(channels);
}

public static ж<Conn> NewConn(map<@string, ChannelProtocolConfig> protocols) {
    return streamws.NewConn(protocols);
}

public static map<@string, ReaderProtocolConfig> NewDefaultReaderProtocols() {
    return streamws.NewDefaultReaderProtocols();
}

public static ж<Reader> NewReader(io.Reader r, bool ping, map<@string, ReaderProtocolConfig> protocols) {
    return streamws.NewReader(r, ping, protocols);
}

public static ж<Reader> NewReaderWithLogger(logr.Logger logger, io.Reader r, bool ping, map<@string, ReaderProtocolConfig> protocols) {
    return streamws.NewReaderWithLogger(logger, r, ping, protocols);
}

} // end wsstream_package
